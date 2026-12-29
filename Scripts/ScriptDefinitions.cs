using System.Text.Json;

namespace XColumn.Scripts
{
    /// <summary>
    /// アプリケーションでWebViewに注入するJavaScriptコードやCSS定義を一元管理する静的クラス。
    /// 各定数は注入用の生コードであり、内容を変更するとページ挙動に直結するため取り扱いに注意してください。
    /// </summary>
    public static class ScriptDefinitions
    {
        #region CSS Definitions

        /// <summary>
        /// メニュー（ヘッダーバナー）を非表示にするCSS定義。
        /// 後半は2026年末から段階移行中の新Web版（data-testid 無し・data-app-frame 構造）用。
        /// 旧UIの header[role=banner] に相当する左ナビ(data-app-frame-nav)のみを対象とし、
        /// 狭幅時の下部バー(data-bottom-bar)と投稿ボタン(data-compose-fab)は旧UIと同様に残す。
        /// </summary>
        public const string CssHideMenu = "header[role=\"banner\"] { display: none !important; } main[role=\"main\"] { align-items: flex-start !important; }"
            + " [data-app-frame-nav] { display: none !important; }"
            // 新Web版の狭幅時、ホーム等の上部に出る「アカウントアイコン／Xロゴ／購入する」の帯（旧UIの左メニュー内にあった要素）。
            // Xロゴ(a[href="/home"])を直接の子に持つ行だけを対象にし、その下のタブ（おすすめ／フォロー中）は残す。
            + " [data-page-header] > div:has(> a[href=\"/home\"]) { display: none !important; }"
            + " [data-app-frame] > div { justify-content: flex-start !important; }";

        /// <summary>リストヘッダー（編集・メンバー・フォロワー等の見出し領域）を非表示にするCSS定義。</summary>
        public const string CssHideListHeader = @"
            [data-testid='primaryColumn'] div:has([data-testid='editListButton']):not(:has([data-testid='cellInnerDiv'])),
            [data-testid='primaryColumn'] div:has(a[href$='/members']):not(:has([data-testid='cellInnerDiv'])),
            [data-testid='primaryColumn'] div:has(a[href$='/followers']):not(:has([data-testid='cellInnerDiv'])) { 
                display: none !important; 
            }
            [data-testid='primaryColumn'] [data-testid='app-bar-back-button'] { display: none !important; }
            [data-testid='primaryColumn'] { padding-top: 0 !important; }

            /* ---- 新Web版 ---- */
            /* ※ body の class（List）はページ内遷移で更新されない場合があるため条件に使わない。
                  リストページかどうかは C# 側（ApplyCustomCss の url.Contains(""/lists/"")）で判定済み。 */
            /* リスト情報ブロック（バナー・リスト名・作成者・メンバー/フォロワー・フォローボタン）
               ※ data-cpft-timeline は2026/12/20頃に廃止されたため使わない。
                 リストの「メンバー」または「フォロワー」リンクを含み、投稿・投稿一覧(ul)・上部バーを含まない div を対象にする。
                 自分で作ったリストではメンバーのリンクが /members/suggested になるため、/members で終わる条件にはしない。
                 投稿本文中のリンクで投稿自体が消えないよう、投稿とその内側は除外する。 */
            main div:has(a[href*='/lists/'][href$='/subscribers'], a[href*='/lists/'][href*='/members']):not(:has([role='article'], ul, [data-top-chrome])):not([role='article']):not([role='article'] *) { display: none !important; }
            /* 上部バーの「戻る」ボタン（言語に依存しないよう位置で指定。狭幅/広幅の2系統どちらも対象） */
            main [data-top-chrome] > div > div:first-child > button { display: none !important; }
        ";

        /// <summary>右サイドバーを非表示にするCSS定義。</summary>
        public const string CssHideRightSidebar = "[data-testid='sidebarColumn'], [data-app-frame] aside { display: none !important; }";

        /// <summary>リツイート・引用のソーシャルコンテキストを非表示にするCSS定義。</summary>
        public const string CssHideSocialContext = @"
            div[data-testid='cellInnerDiv']:has([data-testid='socialContext']),
            .tweet-context,
            .retweet-credit,
            .js-retweet-text { display: none !important; }
        ";

        /// <summary>リプライ（xcolumn-is-reply クラスが付与されたセル）を非表示にするCSS定義。</summary>
        public const string CssHideRepliesClass = ".xcolumn-is-reply { display: none !important; }";

        /// <summary>
        /// メディア（画像・動画）の表示倍率を変更するCSSを生成します。
        /// </summary>
        /// <param name="scale">倍率（1.0 = 100%）。</param>
        public static string GetMediaScaleCss(double scale)
        {
            // カルチャ（地域設定）によるカンマ(,)バグを防ぐため InvariantCulture を使用
            string percentStr = (scale * 100).ToString(System.Globalization.CultureInfo.InvariantCulture);

            return $@"
                /* メディアコンテナ全体の高さを制限する */

                div[aria-labelledby] > div:has([data-testid=""tweetPhoto""]),
                div[aria-labelledby] > div:has([data-testid=""videoPlayer""]) {{
                    width: {percentStr}% !important;
                    margin-top: 4px !important;
                    margin-bottom: 4px !important;
                    overflow: hidden !important;  
                    border-radius: 8px !important;
                }}
            ";
        }

        #endregion

        #region JavaScript Definitions

        /// <summary>キー入力検知スクリプト（ESCキー対応。ダイアログ表示中はX標準動作に委ねる）。</summary>
        public const string ScriptDetectKeyInput = @"
            (function() {
                if (window.xColumnKeyHook) return;
                window.xColumnKeyHook = true;
                document.addEventListener('keydown', (e) => {
                    // ESCキーが押された場合
                    if (e.key === 'Escape') {
                        // ダイアログ（画像表示、ツイート作成画面など）が開いているかチェック
                        const dialogs = document.querySelectorAll('div[role=""dialog""]');
                        let hasVisibleDialog = false;
                        for (const d of dialogs) {
                            if (d.offsetParent !== null) { 
                                hasVisibleDialog = true;
                                break;
                            }
                        }
                        // ダイアログが表示されている場合は、X標準の動作に任せる
                        if (hasVisibleDialog) {
                            return;
                        }
                        // ダイアログがない場合のみ、アプリ側の戻る動作を要求
                        window.chrome.webview.postMessage(JSON.stringify({ type: 'keyInput', key: 'Escape' }));
                    }
                });
            })();
        ";

        /// <summary>
        /// スクロール位置を sessionStorage に保存・復元するスクリプト。
        /// </summary>
        public const string ScriptPreserveScrollPosition = @"
            (function() {
                if (window.xColumnScrollRestorer) return;
                window.xColumnScrollRestorer = true;

                // ブラウザ標準の復元機能を無効化
                if ('scrollRestoration' in history) {
                    history.scrollRestoration = 'manual';
                }

                const CELL_SELECTOR = 'div[data-testid=""cellInnerDiv""]';

                // 復元中フラグ。
                // 復元のために発生したスクロールを保存してしまうと、ズレが sessionStorage に
                // 蓄積して『戻るたびに過去方向へ流れていく』ため抑止する。
                let isRestoring = false;

                function getKey() {
                    return 'xc_scroll_' + window.location.pathname; 
                }

                // 画面上端に見えているポストの status ID と、そのセル上端の位置を取得する。
                // ピクセル位置ではなく『どのポストが上端にあったか』で復元することで、
                // 画像の遅延読み込みや新着ポストの差し込みで高さが変わってもズレない。
                function getTopAnchor() {
                    try {
                        const cells = document.querySelectorAll(CELL_SELECTOR);
                        for (let i = 0; i < cells.length; i++) {
                            const rect = cells[i].getBoundingClientRect();
                            if (rect.height <= 0) continue;
                            if (rect.bottom <= 4) continue;   // まだ画面上端より上にある
                            const link = cells[i].querySelector('a[href*=""/status/""]');
                            if (!link) continue;              // ポスト以外のセルは飛ばす
                            const m = (link.getAttribute('href') || '').match(/\/status\/(\d+)/);
                            if (!m) continue;
                            return { id: m[1], offset: Math.round(rect.top) };
                        }
                    } catch (e) { }
                    return null;
                }

                // 位置を保存する関数 (0も許容する)
                function saveCurrentPosition() {
                    if (isRestoring) return;
                    try {
                        const data = { y: window.scrollY };
                        const anchor = getTopAnchor();
                        if (anchor) { data.id = anchor.id; data.offset = anchor.offset; }
                        sessionStorage.setItem(getKey(), JSON.stringify(data));
                    } catch (e) { }
                }

                // 保存値の読み出し（旧形式=数値のみ とも互換）
                function loadSavedPosition() {
                    try {
                        const raw = sessionStorage.getItem(getKey());
                        if (raw === null || raw === '') return null;
                        if (raw.charAt(0) === '{') return JSON.parse(raw);
                        const y = parseInt(raw, 10);
                        return isNaN(y) ? null : { y: y };
                    } catch (e) { return null; }
                }

                // スクロール時の保存（デバウンスあり）
                let saveTimer;
                window.addEventListener('scroll', () => {
                    clearTimeout(saveTimer);
                    saveTimer = setTimeout(saveCurrentPosition, 200);
                }, { passive: true });

                // --- リンククリックや操作時に即座に保存する ---
                // これにより、スクロール直後に画像を開いても現在の位置が確実に保存されます
                ['mousedown', 'touchstart'].forEach(evt => {
                    window.addEventListener(evt, saveCurrentPosition, { passive: true });
                });

                let restoreTimers = [];

                function clearRestoreTimers() {
                    if (restoreTimers.length > 0) {
                        restoreTimers.forEach(id => clearTimeout(id));
                        restoreTimers = [];
                    }
                }

                function cancelRestoration() {
                    clearRestoreTimers();
                    // ユーザーが自分でスクロールした場合は、その位置を正として保存し直す
                    if (isRestoring) {
                        isRestoring = false;
                        saveCurrentPosition();
                    }
                }

                ['wheel', 'touchmove', 'keydown', 'mousedown'].forEach(evt => {
                    window.addEventListener(evt, cancelRestoration, { passive: true, capture: true });
                });

                // 保存位置へ寄せる。アンカー(ポストID)が見つかればそれを最優先で使う。
                function applySavedPosition(saved, allowPixelFallback) {
                    if (saved.id) {
                        const link = document.querySelector(CELL_SELECTOR + ' a[href*=""/status/' + saved.id + '""]');
                        const cell = (link && link.closest) ? link.closest(CELL_SELECTOR) : null;
                        if (cell) {
                            const diff = cell.getBoundingClientRect().top - (saved.offset || 0);
                            if (Math.abs(diff) > 2) window.scrollBy(0, diff);
                            return true;
                        }
                        // まだ描画されていない間は、概算としてピクセル位置で近くまで寄せる
                        if (!allowPixelFallback) return false;
                    }
                    const targetY = saved.y;
                    if (typeof targetY === 'number' && !isNaN(targetY)) {
                        if (document.documentElement.scrollHeight >= targetY) {
                            if (Math.abs(window.scrollY - targetY) > 10) {
                                window.scrollTo(0, targetY);
                            }
                        }
                    }
                    return false;
                }

                function restorePosition() {
                    clearRestoreTimers();
                    isRestoring = false;

                    const saved = loadSavedPosition();
                    if (!saved) return;

                    isRestoring = true;

                    // 一度きりではなく、画像読み込みで高さが変わる間も繰り返しアンカーへ補正する
                    const attempts = [0, 50, 150, 300, 500, 800, 1200, 2000, 3000];
                    attempts.forEach((delay, index) => {
                        const timerId = setTimeout(() => {
                            applySavedPosition(saved, index < 3);
                            if (index === attempts.length - 1) {
                                isRestoring = false;
                                saveCurrentPosition();   // 最終位置を正として保存し直す
                            }
                        }, delay);
                        restoreTimers.push(timerId);
                    });
                }

                if (document.readyState === 'complete') {
                    restorePosition();
                } else {
                    window.addEventListener('load', restorePosition);
                }

                window.addEventListener('popstate', () => {
                    setTimeout(restorePosition, 50);
                });
                
                const originalPushState = history.pushState;
                history.pushState = function() {
                    // 遷移『前』のパスで現在位置を確定保存しておく
                    saveCurrentPosition();
                    originalPushState.apply(this, arguments);
                    setTimeout(restorePosition, 50);
                };
            })();
        ";

        /// <summary>リプライ検出スクリプト（返信ツイートのセルに xcolumn-is-reply クラスを付与）。</summary>
        public const string ScriptDetectReplies = @"
            (function() {
                if (window.xColumnReplyDetector) return;
                window.xColumnReplyDetector = true;
                const replyKeywords = ['返信先', 'Replying to'];
                function detect() {
                    const cells = document.querySelectorAll('div[data-testid=""cellInnerDiv""]:not(.xcolumn-checked)');
                    cells.forEach(cell => {
                        cell.classList.add('xcolumn-checked');
                        const tweet = cell.querySelector('article[data-testid=""tweet""]');
                        if (!tweet) return;
                        const body = tweet.querySelector('[data-testid=""tweetText""]');
                        const header = tweet.querySelector('[data-testid=""User-Name""]');
                        const walker = document.createTreeWalker(tweet, NodeFilter.SHOW_TEXT, null, false);
                        let node;
                        while(node = walker.nextNode()) {
                            const text = node.textContent;
                            if (replyKeywords.some(kw => text.includes(kw))) {
                                if (body && body.contains(node)) continue;
                                if (header && header.contains(node)) continue;
                                cell.classList.add('xcolumn-is-reply');
                                break;
                            }
                        }
                    });
                }
                setInterval(detect, 500);
            })();
        ";

        /// <summary>入力監視スクリプト（IME対応。入力中状態を inputState メッセージで通知）。</summary>
        public const string ScriptDetectInput = @"
            (function() {
                if (window.xColumnInputDetector) return;
                window.xColumnInputDetector = true;
                let isComposing = false;
                // Shadow DOM の中にフォーカスがある場合は、実際にフォーカスされている要素までたどる
                function deepActiveElement() {
                    let el = document.activeElement;
                    while (el && el.shadowRoot && el.shadowRoot.activeElement) el = el.shadowRoot.activeElement;
                    return el;
                }
                function notify() {
                    const el = deepActiveElement();
                    // IFRAME: チャット（xchat の埋め込み表示）などは入力欄が iframe の中にあり、
                    // 親ページからは iframe 要素にフォーカスがあるようにしか見えないため、入力中とみなす
                    const isInput = !!(isComposing || (el && (['INPUT', 'TEXTAREA', 'IFRAME'].includes(el.tagName) || el.isContentEditable)));
                    window.chrome.webview.postMessage(JSON.stringify({ type: 'inputState', val: isInput }));
                }
                document.addEventListener('focus', notify, true);
                document.addEventListener('blur', notify, true);
                // フォーカスが iframe の中へ移る・戻るときは親ページの focus/blur が発生しないため、window 側でも検知する
                window.addEventListener('blur', () => setTimeout(notify, 0));
                window.addEventListener('focus', () => setTimeout(notify, 0));
                document.addEventListener('compositionstart', () => { isComposing = true; notify(); }, true);
                document.addEventListener('compositionend', () => { isComposing = false; notify(); }, true);
                notify();
            })();
        ";

        /// <summary>トレンド/検索リンクのクリックを横取りし、新規カラムでの検索を要求するスクリプト。</summary>
        public const string ScriptTrendingClick = @"
            (function() {
                if (window.xColumnTrendingHook) return;
                window.xColumnTrendingHook = true;
                document.addEventListener('click', function(e) {
                    if (!window.location.href.includes('/explore/')) return;
                    const target = e.target;
                    const anchor = target.closest('a');
                    if (anchor) {
                        const href = anchor.getAttribute('href');
                        if (href && (href.includes('/search') || href.includes('q='))) {
                            const fullUrl = new URL(href, window.location.origin).href;
                            postNewColumn(fullUrl);
                            e.preventDefault(); e.stopPropagation();
                            return;
                        }
                    }
                    const trendDiv = target.closest('div[data-testid=""trend""]');
                    if (trendDiv) {
                        const lines = trendDiv.innerText.split('\n');
                        let keyword = '';
                        const ignoreWords = ['トレンド', 'おすすめ', 'さらに表示', 'Show more', 'Topic', 'Promoted'];
                        for (let line of lines) {
                            line = line.trim();
                            if (!line) continue;
                            if (line.startsWith('#')) { keyword = line; break; }
                            if (/^\d+$/.test(line)) continue;
                            if (line.includes('·')) continue;
                            if (/\d/.test(line) && (line.includes('件') || line.includes('posts'))) continue;
                            if (ignoreWords.includes(line)) continue;
                            if (line.endsWith('のトレンド')) continue;
                            if (line === '.' || line === ',') continue;
                            keyword = line;
                            break;
                        }
                        if (keyword) {
                            const searchUrl = 'https://x.com/search?q=' + encodeURIComponent(keyword);
                            postNewColumn(searchUrl);
                            e.preventDefault(); e.stopPropagation();
                        }
                    }
                }, true); 
                function postNewColumn(url) {
                    window.chrome.webview.postMessage(JSON.stringify({ type: 'openNewColumn', url: url }));
                }
            })();
        ";

        /// <summary>横スクロール同期スクリプト（Shift+Wheel / 横ホイールを horizontalScroll で通知）。</summary>
        public const string ScriptScrollSync = @"
            (function() {
                if (window.xColumnScrollHook) return;
                window.xColumnScrollHook = true;
                window.addEventListener('wheel', (e) => {
                    let delta = 0;
                    if (e.shiftKey && e.deltaY !== 0) delta = e.deltaY;
                    else if (e.deltaX !== 0) delta = e.deltaX;
                    if (delta !== 0) {
                        window.chrome.webview.postMessage(JSON.stringify({ type: 'horizontalScroll', delta: delta }));
                        e.preventDefault(); e.stopPropagation();
                    }
                }, { passive: false });
            })();
        ";

        /// <summary>
        /// スクロール状態（トップにいるか）をC#に通知する固定許容誤差(1px)版スクリプト。
        /// 許容誤差を設定で変えたい場合は <see cref="GetScrollStateNotifierScript(int)"/> を使用してください。
        /// </summary>
        public const string ScriptScrollStateNotifier = @"
            (function() {
                if (window.xColumnScrollNotifier) return;
                window.xColumnScrollNotifier = true;

                let lastState = null;
                function checkScroll() {
                    const y = window.scrollY || document.documentElement.scrollTop || 0;
                    const isTop = (y <= 1.0); // 1px以下のズレはトップとみなす
                    if (lastState !== isTop) {
                        lastState = isTop;
                        try {
                            window.chrome.webview.postMessage(JSON.stringify({ type: 'scrollState', isTop: isTop }));
                        } catch(e) {}
                    }
                }

                let scrollTimer;
                window.addEventListener('scroll', () => {
                    if (scrollTimer) cancelAnimationFrame(scrollTimer);
                    scrollTimer = requestAnimationFrame(checkScroll);
                }, { passive: true });

                // 初回チェック
                setTimeout(checkScroll, 500);
            })();
        ";

        /// <summary>
        /// スクロール状態（トップにいるか）をC#に通知するスクリプトを生成します。
        /// 設定で指定された許容誤差(px)をスクリプト内に埋め込み、実行時にも window 変数経由で参照します。
        /// </summary>
        /// <param name="tolerance">トップ判定の許容誤差（ピクセル）。</param>
        public static string GetScrollStateNotifierScript(int tolerance)
        {
            return $@"
            // 即時反映のために変数をグローバル領域に定義・更新する
            window.xColumnScrollTolerance = {tolerance};

            (function() {{
                // 既に初期化済みなら以降のイベント登録はスキップ
                if (window.xColumnScrollNotifier) return;
                window.xColumnScrollNotifier = true;

                let lastState = null;
                function checkScroll() {{
                    const y = window.scrollY || document.documentElement.scrollTop || 0;
                    
                    // 固定値ではなく、常にグローバル変数を参照して判定する
                    const currentTolerance = window.xColumnScrollTolerance !== undefined ? window.xColumnScrollTolerance : {tolerance};
                    const isTop = (y <= currentTolerance); 

                    if (lastState !== isTop) {{
                        lastState = isTop;
                        try {{
                            window.chrome.webview.postMessage(JSON.stringify({{ type: 'scrollState', isTop: isTop }}));
                        }} catch(e) {{}}
                    }}
                }}

                let scrollTimer;
                window.addEventListener('scroll', () => {{
                    if (scrollTimer) cancelAnimationFrame(scrollTimer);
                    scrollTimer = requestAnimationFrame(checkScroll);
                }}, {{ passive: true }});

                // 初回チェック
                setTimeout(checkScroll, 500);
            }})();
            ";
        }

        /// <summary>
        /// YouTubeのリンクカードのクリックを、設定に応じてPiP再生／外部リンクに振り替えるスクリプト。
        /// 「動画クリック時に自動でPiPを開く」がOFFのときは何もせず、
        /// ScriptInterceptClick 側で「リンク（外部サイト）を開く場所」の設定に従って処理されます。
        /// </summary>
        public const string ScriptYouTubeClick = @"
            (function() {
                if (window.xColumnYTHook) return;
                window.xColumnYTHook = true;

                // 文字列から YouTube 動画IDを抽出（watch / youtu.be / embed / live / shorts 対応）
                function extractYouTubeId(str) {
                    if (!str) return null;
                    let m;
                    m = str.match(/[?&]v=([\w-]{6,})/);            if (m) return m[1];
                    m = str.match(/youtu\.be\/([\w-]{6,})/);        if (m) return m[1];
                    m = str.match(/\/embed\/([\w-]{6,})/);          if (m) return m[1];
                    m = str.match(/\/live\/([\w-]{6,})/);           if (m) return m[1];
                    m = str.match(/\/shorts\/([\w-]{6,})/);         if (m) return m[1];
                    return null;
                }

                // ツイート本文・リンクから YouTube ID を探す
                function findYouTubeIdInTweet(article) {
                    if (!article) return null;
                    // 1. 本文テキスト（表示URLがyoutubeのことが多い）
                    const textNode = article.querySelector('[data-testid=""tweetText""]');
                    if (textNode) {
                        const id = extractYouTubeId(textNode.textContent || '');
                        if (id) return id;
                    }
                    // 2. アンカーの表示テキスト or href
                    const anchors = article.querySelectorAll('a');
                    for (const a of anchors) {
                        let id = extractYouTubeId(a.textContent || '');
                        if (id) return id;
                        id = extractYouTubeId(a.href || '');
                        if (id) return id;
                    }
                    return null;
                }

                document.addEventListener('click', function(e) {
                const target = e.target;
                if (!target || !target.closest) return;

                // 「動画クリック時に自動でPiPを開く」がOFFのときは何もしない。
                // リンクカードは ScriptInterceptClick 側で外部リンクとして扱われ、
                // 「リンク（外部サイト）を開く場所」の設定に従って開かれる。
                if (window.xColumnAutoPipForVideo !== true) return;

                // 対象はリンクカードのみ。X上にアップされた動画は従来の再生経路を使う
                const card = target.closest('[data-testid^=""card.""]');
                if (!card) return;

                // カード自体がYouTubeのものかを確認する。
                // 本文にYouTubeのURLがあるだけの別サイトのカードを誤判定しないため。
                if (!/youtube\.com|youtu\.be/i.test(card.textContent || '')) return;

                const article = card.closest('article[data-testid=""tweet""]');
                const rawId = findYouTubeIdInTweet(article);
                // YouTubeの動画IDは常に11文字。表示テキストの省略で切り詰められたIDを弾く
                const id = (rawId && rawId.length === 11) ? rawId : null;

                if (id) {
                    e.preventDefault(); e.stopPropagation();
                    const watchUrl = 'https://www.youtube.com/watch?v=' + id;
                    try { window.chrome.webview.postMessage(JSON.stringify({ type: 'openPipVideo', url: watchUrl })); } catch(err) {}
                    return;
                }

                // 動画IDを特定できないYouTubeカード（youtube.com/@name/live などのチャンネルURL、
                // 表示が省略されてIDが欠けたケース）は外部リンクとして開く。
                // t.co が元のURLへリダイレクトするため、確実に目的のページへ到達する。
                const ytWrapper = card.closest('[data-testid=""card.wrapper""]') || card;
                let ytAnchor = target.closest('a[href]');
                if (!ytAnchor || !ytWrapper.contains(ytAnchor)) {
                    ytAnchor = ytWrapper.querySelector('a[href]');
                }
                let ytUrl = ytAnchor ? ytAnchor.href : null;
                if (!ytUrl && article) {
                    // Liveカードはカード内にアンカーを持たない（button で描画される）ため、
                    // ポスト内の t.co リンクを使う
                    const ytTco = article.querySelector('a[href^=""https://t.co/""]');
                    if (ytTco) ytUrl = ytTco.href;
                }
                if (ytUrl && /^https?:\/\//i.test(ytUrl)) {
                    e.preventDefault(); e.stopPropagation();
                    try { window.chrome.webview.postMessage(JSON.stringify({ type: 'openExternalLink', url: ytUrl })); } catch(err) {}
                }
                }, true);
            })();
        ";

        /// <summary>
        /// YouTube watchページの動画プレイヤーをPiPウィンドウ全面に広げ、
        /// ヘッダー・サイドバー・関連動画などのUIを隠すスクリプト。
        /// YouTube側のDOM変更で効かなくなる可能性があるため、失敗しても安全に無視される作り。
        /// </summary>
        public const string YouTubeFullBleedScript = @"
            (function() {
                function applyFullBleed() {
                    try {
                        let style = document.getElementById('xcolumn-pip-style');
                        if (!style) {
                            style = document.createElement('style');
                            style.id = 'xcolumn-pip-style';
                            (document.head || document.documentElement).appendChild(style);
                        }
                        style.textContent = `
                            /* ページ全体の余白除去・スクロール禁止 */
                            html, body { margin:0 !important; padding:0 !important; overflow:hidden !important; background:#000 !important; }
                            /* 動画要素をウィンドウ全面に固定 */
                            video.html5-main-video {
                                position: fixed !important;
                                top: 0 !important; left: 0 !important;
                                width: 100vw !important; height: 100vh !important;
                                object-fit: contain !important;
                                background: #000 !important;
                                z-index: 2147483647 !important;
                            }
                            /* プレイヤーのコンテナも全面に */
                            #movie_player, .html5-video-player, .html5-video-container {
                                position: fixed !important;
                                top: 0 !important; left: 0 !important;
                                width: 100vw !important; height: 100vh !important;
                                background: #000 !important;
                                z-index: 2147483646 !important;
                            }
                            /* プレイヤー以外のUI（ヘッダー・関連動画・コメント等）を隠す */
                            #masthead-container, #secondary, #below, ytd-merch-shelf-renderer,
                            #related, ytd-comments, #comments, tp-yt-app-drawer, #guide,
                            .ytp-pause-overlay { display: none !important; }
                        `;
                    } catch(e) {}
                }
                applyFullBleed();
                // YouTubeはSPAで描画が遅延するため、数回追従させる
                let n = 0;
                const iv = setInterval(() => { applyFullBleed(); if (++n > 10) clearInterval(iv); }, 500);
            })();
        ";

        /// <summary>
        /// フォーカスモードのFocusWebViewでYouTubeプレイヤーを全面表示するスクリプト。</summary>
        public const string YouTubeFocusFullBleedScript = @"
            (function() {
                function applyFullBleed() {
                    try {
                        let style = document.getElementById('xcolumn-focus-yt-style');
                        if (!style) {
                            style = document.createElement('style');
                            style.id = 'xcolumn-focus-yt-style';
                            (document.head || document.documentElement).appendChild(style);
                        }
                        style.textContent = `
                            html, body { margin:0 !important; padding:0 !important; overflow:hidden !important; background:#000 !important; }
                            video.html5-main-video {
                                position: fixed !important; top:0 !important; left:0 !important;
                                width:100vw !important; height:100vh !important;
                                object-fit: contain !important; background:#000 !important; z-index:2147483647 !important;
                            }
                            #movie_player, .html5-video-player, .html5-video-container {
                                position: fixed !important; top:0 !important; left:0 !important;
                                width:100vw !important; height:100vh !important; background:#000 !important; z-index:2147483646 !important;
                            }
                            #masthead-container, #secondary, #below, ytd-merch-shelf-renderer,
                            #related, ytd-comments, #comments, tp-yt-app-drawer, #guide,
                            .ytp-pause-overlay { display:none !important; }
                        `;
                    } catch(e) {}
                }
                applyFullBleed();
                let n = 0;
                const iv = setInterval(() => { applyFullBleed(); if (++n > 10) clearInterval(iv); }, 500);
            })();
        ";

        /// <summary>
        /// カラム内でのあらゆる遷移（リンククリック、SPA内部遷移）を横取りし、
        /// カラムの表示を維持したままモーダル(フォーカスモード)での表示をアプリに要求するスクリプト。
        /// リンクカード（サムネイル付きのリンク）のクリックは、外部リンクとしてアプリに委譲します。
        /// </summary>
        public const string ScriptInterceptClick = @"
    (function() {
        if (window.xColumnInterceptHook) return;
        window.xColumnInterceptHook = true;

        function log(msg) {
            try { window.chrome.webview.postMessage(JSON.stringify({ type: 'debugLog', message: msg })); } catch(e) {}
        }

        const isFocusTarget = (url) => {
            if (!url) return false;
            return url.includes('/status/') || url.includes('/settings');
        };

        // 設定値を見て、横取り（インターセプト）すべきかを判定する
        const shouldIntercept = (url) => {
            if (!isFocusTarget(url)) return false;
            
            const isMediaUrl = url.includes('/photo/') || url.includes('/video/');
            // メディアクリックの遷移が無効なら横取りしない
            if (isMediaUrl && window.xColumnDisableMediaFocus === true) return false;
            // ツイートクリックの遷移が無効なら横取りしない
            if (!isMediaUrl && window.xColumnDisableTweetFocus === true) return false;
            // 投稿画面は除外
            if (url.includes('/compose/') || url.includes('/intent/')) return false;
            
            return true;
        };

        const originalReplace = history.replaceState;
        history.replaceState = function(state, title, url) {
            try {
                const fullUrl = new URL(url, window.location.href).href;
                if (shouldIntercept(fullUrl)) {
                    // SPA遷移時（主に横スワイプなど）は動画判定が難しいためデフォルトfalse
                    window.chrome.webview.postMessage(JSON.stringify({ type: 'openFocusMode', url: fullUrl, isVideo: false }));
                    return;
                }
            } catch(e) {}
            return originalReplace.apply(this, arguments);
        };

        document.addEventListener('click', function(e) {

            // --- リンクカード（外部サイトのサムネイル）クリック ---
            // カード画像は card.layoutLarge.media が media 判定に含まれるため、
            // 従来は /photo/1 に振り替えられて画像だけが拡大表示されていた。
            // ここでリンク先URLを拾い、「リンク（外部サイト）を開く場所」の設定に従って開く。
            const cardWrapper = e.target.closest('[data-testid=""card.wrapper""]');
            if (cardWrapper) {
                // 自動PiPがONのYouTubeカードだけは ScriptYouTubeClick に委ねる（二重に開くのを防止）
                const isPipYouTubeCard = (window.xColumnAutoPipForVideo === true) &&
                                         /youtube\.com|youtu\.be/i.test(cardWrapper.textContent || '');

                if (!isPipYouTubeCard) {
                    // 1. カード内のアンカーを優先（layoutLarge の通常カード）
                    let cardAnchor = e.target.closest('a[href]');
                    if (!cardAnchor || !cardWrapper.contains(cardAnchor)) {
                        cardAnchor = cardWrapper.querySelector('a[href]');
                    }
                    let cardUrl = cardAnchor ? cardAnchor.href : null;

                    // 2. カード内にアンカーが無い場合（YouTube Live等、button で描画されるカード）は
                    //    ポスト内の t.co リンクを使う。カードは本文の1つ目のリンクから生成されるため、
                    //    最初に見つかった t.co を採用する。
                    if (!cardUrl) {
                        const cardTweet = cardWrapper.closest('article[data-testid=""tweet""]');
                        if (cardTweet) {
                            const tco = cardTweet.querySelector('a[href^=""https://t.co/""]');
                            if (tco) cardUrl = tco.href;
                        }
                    }

                    const isXUrl = cardUrl ? /^https?:\/\/([\w-]+\.)*(x|twitter)\.com\//i.test(cardUrl) : true;

                    // URLを特定できない（投票カード等）／X内リンクの場合は従来動作にフォールバック
                    if (cardUrl && !isXUrl && /^https?:\/\//i.test(cardUrl)) {
                        e.preventDefault();
                        e.stopPropagation();
                        try {
                            window.chrome.webview.postMessage(JSON.stringify({
                                type: 'openExternalLink', url: cardUrl
                            }));
                        } catch(err) {}
                        return;
                    }
                }
            }

            const media = e.target.closest('[data-testid=""tweetPhoto""]') || 
                          e.target.closest('[data-testid=""videoPlayer""]') ||
                          e.target.closest('[data-testid=""videoComponent""]') ||
                          e.target.closest('[data-testid=""card.layoutLarge.media""]');

            // クリックされた要素が動画プレイヤー関連かどうか判定
            const isVideoElement = e.target.closest('[data-testid=""videoComponent""]') != null || 
                                   e.target.closest('[data-testid=""videoPlayer""]') != null ||
                                   e.target.closest('[data-testid=""playButton""]') != null ||
                                   e.target.closest('video') != null;

            // メディアクリック時の遷移無効化
            if (media && window.xColumnDisableMediaFocus === true) {
                return;
            }

            // 画像の「次へ」「前へ」スライダーのクリック時、メディア無効化設定ならSPAに任せる
            const isMediaArrow = e.target.closest('[aria-label=""Next slide""]') || 
                                 e.target.closest('[aria-label=""Previous slide""]') ||
                                 e.target.closest('[aria-label=""次のスライド""]') ||
                                 e.target.closest('[aria-label=""前のスライド""]');
            if (isMediaArrow && window.xColumnDisableMediaFocus === true) {
                return;
            }

            let anchor = e.target.closest('a');
            let url = anchor ? anchor.href : null;

            if (media) { 
                 const currentTweet = media.closest('article[data-testid=""tweet""]'); 

                 // 引用リポストの引用元は article ではなく div[role=""link""] でラップされる。
                 // 外側ポストの <time> から URL を取ると別ポストのIDになり、
                 // /photo/1 を付けた結果「このページは存在しません」になるため別扱いにする。
                 // リンクカード等の role=""link"" を誤検知しないよう <time> の有無で絞る。
                 const quotedCandidate = media.closest('div[role=""link""]');
                 const quoted = (quotedCandidate && currentTweet
                                 && currentTweet.contains(quotedCandidate)
                                 && quotedCandidate !== currentTweet
                                 && quotedCandidate.querySelector('time'))
                              ? quotedCandidate : null;

                 if (quoted) {
                     // 引用元ブロック内で完結するリンクだけを信頼する（外側のアンカーは採用しない）
                     let quotedUrl = (anchor && quoted.contains(anchor) && anchor.href.includes('/status/'))
                                   ? anchor.href : null;

                     if (!quotedUrl) {
                         // アンカーで包まれていない構造のため、引用元内の <time> のリンクを探す
                         const qTimeEl = quoted.querySelector('time');
                         const qTimeAnchor = qTimeEl ? qTimeEl.closest('a') : null;
                         if (qTimeAnchor && quoted.contains(qTimeAnchor) && qTimeAnchor.href.includes('/status/')) {
                             quotedUrl = qTimeAnchor.href;
                         }
                     }

                     // 引用元のURLを特定できない場合は横取りせず、X本来の遷移に任せる
                     if (!quotedUrl) {
                         log('Quoted media: URL not resolvable, fallback to native');
                         return;
                     }
                     url = quotedUrl;
                 }
                 else if (currentTweet) { 
                     const timeEl = currentTweet.querySelector('time'); 
                     const timeAnchor = timeEl ? timeEl.closest('a') : null; 
                     const correctUrl = timeAnchor ? timeAnchor.href : null;
                     
                     const anchorTweet = anchor ? anchor.closest('article[data-testid=""tweet""]') : null; 
                     const isAnchorInDifferentTweet = anchorTweet && anchorTweet !== currentTweet; 
                     
                     const getId = (u) => { 
                         const m = u ? u.match(/\/status\/(\d+)/) : null; 
                         return m ? m[1] : 'unknown'; 
                     }; 
                     const correctId = getId(correctUrl); 
                     const anchorId = getId(url); 
                     
                     if (!url || isAnchorInDifferentTweet || (correctId !== 'unknown' && anchorId !== correctId)) { 
                         url = correctUrl; 
                     } 
                 }
            }

            if (!url) return;

            // 横取り判定を通った場合のみ、C#にフォーカスモード起動を要求する
            if (shouldIntercept(url)) {
                if (media && url.includes('/status/') && !url.includes('/photo/') && !url.includes('/video/')) {
                    try {
                        const urlObj = new URL(url);
                        urlObj.pathname = urlObj.pathname.replace(/\/$/, '') + '/photo/1';
                        url = urlObj.toString();
                    } catch(e) {}
                }

                log('Opening Focus Mode: ' + url + ' (isVideo: ' + isVideoElement + ')');
                
                // isVideo プロパティを含めて送信
                window.chrome.webview.postMessage(JSON.stringify({ 
                    type: 'openFocusMode', 
                    url: url, 
                    isVideo: isVideoElement 
                }));
                
                e.preventDefault();
                e.stopPropagation();
            }
        }, true);
    })();";

        /// <summary>
        /// フォーカスモード遷移時に対象ツイートのメディアを自動でクリック展開するスクリプト。
        /// </summary>
        public const string ScriptMediaExpand = @"
            (function() {
                // フラグ確認
                if (window.xColumnForceExpand !== true) return;

                // URLからツイートIDを抽出
                const match = window.location.href.match(/\/status\/(\d+)/);
                const targetId = match ? match[1] : null;

                let attempts = 0;
                const maxAttempts = 50; 
                const interval = setInterval(() => {
                    attempts++;
                    if (attempts > maxAttempts) { clearInterval(interval); return; }

                    // モーダルが既に開いているかチェック
                    const modal = document.querySelector('div[role=""dialog""][aria-modal=""true""]');
                    
                    // モーダルの枠だけでなく、中身の画像/動画が実際にロードされるまで待機する
                    if (modal) {
                        const img = modal.querySelector('img');
                        const vid = modal.querySelector('video');
                        if ((img && img.src && !img.src.includes('data:image')) || vid) {
                            window.xColumnForceExpand = false;
                            clearInterval(interval);
                            return;
                        }
                    }

                    // モーダルが開いていない場合、ターゲットIDを持つツイートを探す
                    if (!modal) {
                        let targetArticle = null;
                        if (targetId) {
                            const articles = document.querySelectorAll('article[data-testid=""tweet""]');
                            for (const art of articles) {
                                const timeLink = art.querySelector('a[href*=""/status/""]');
                                if (timeLink && timeLink.href.includes(targetId)) {
                                    targetArticle = art;
                                    break;
                                }
                            }
                        } else {
                            targetArticle = document.querySelector('article[data-testid=""tweet""]');
                        }

                        if (targetArticle) {
                            const targetMedia = targetArticle.querySelector('[data-testid=""tweetPhoto""]') || 
                                                targetArticle.querySelector('[data-testid=""videoPlayer""]') ||
                                                targetArticle.querySelector('[data-testid=""card.layoutLarge.media""]');
                    
                            if (targetMedia) {
                                const clickEvent = new MouseEvent('click', { view: window, bubbles: true, cancelable: true });
                                targetMedia.dispatchEvent(clickEvent);
                                clearInterval(interval);
                                window.xColumnForceExpand = false;
                            }
                        }
                    }
                }, 200);
            })();
        ";

        /// <summary>サイドバー/プロフィール情報から自分のリストページ(/lists)へ遷移するスクリプト。</summary>
        public const string ScriptClickListButton = @"
            (function() {
                // 1. プロフィールリンクからユーザー名を抽出してURLを生成 (最も確実)
                // プロフィールボタンは極小ウィンドウでも表示され続けることが多いため
                const profileLink = document.querySelector('a[data-testid=""AppTabBar_Profile_Link""]');
                if (profileLink) {
                    const username = profileLink.getAttribute('href').replace('/', '');
                    // 正常なユーザー名（空でない、かつ 'home' でない）が取れた場合
                    if (username && username !== 'home' && username !== 'explore') {
                        window.location.replace('/' + username + '/lists');
                        return 'clicked';
                    }
                }

                // 2. サイドバーの「リスト」ボタンが直接見える場合はそれを使う
                const listLink = document.querySelector('a[data-testid=""AppTabBar_Lists_Link""]') || 
                                 document.querySelector('a[href$=""/lists""][role=""link""]');
                if (listLink) {
                    window.location.replace(listLink.href);
                    return 'clicked';
                }

                // 3. 左下のアカウントバッジからユーザー名を抽出
                const accountBadge = document.querySelector('[data-testid=""SideNav_AccountSwitcher_Badge""]');
                if (accountBadge) {
                    const match = accountBadge.innerText.match(/@(\w+)/);
                    if (match && match[1]) {
                        window.location.replace('/' + match[1] + '/lists');
                        return 'clicked';
                    }
                }

                // ---- 以下は新Web版（data-testid 無し）用 ----
                // 新Web版の狭幅レイアウトでは、プロフィール/リストへのリンクは
                // 左上の「アカウントメニュー」（ドロワー）を開いた時だけDOMに現れる。
                const RESERVED = ['i', 'settings', 'home', 'explore'];

                // 4. ドロワー内（または広幅時の左ナビ）の「リスト」リンク: /ユーザー名/lists
                const newListLink = [...document.querySelectorAll('a[href$=""/lists""]')].find(a => {
                    const m = (a.getAttribute('href') || '').match(/^\/([A-Za-z0-9_]{1,15})\/lists$/);
                    return m && !RESERVED.includes(m[1].toLowerCase());
                });
                if (newListLink) {
                    window.location.replace(newListLink.getAttribute('href'));
                    return 'clicked';
                }

                // 5. ドロワー内の「アカウント切り替え」リンク: /ユーザー名/switch からユーザー名を取得
                const switchLink = document.querySelector('a[href$=""/switch""]');
                if (switchLink) {
                    const m = (switchLink.getAttribute('href') || '').match(/^\/([A-Za-z0-9_]{1,15})\/switch$/);
                    if (m && !RESERVED.includes(m[1].toLowerCase())) {
                        window.location.replace('/' + m[1] + '/lists');
                        return 'clicked';
                    }
                }

                // 6. アカウントメニューが閉じている場合は開き、C#側の再実行を待つ（言語非依存: アバター入りボタンで特定）
                const accountBtn = document.querySelector('[data-page-header] button:has(.x-avatar)');
                if (accountBtn) {
                    if (!window.xColumnAccountMenuOpened) {
                        window.xColumnAccountMenuOpened = true;
                        accountBtn.click();
                    }
                    return 'pending';
                }

                return 'not_found';
            })();
        ";

        /// <summary>
        /// バグ報告用のDOM診断スクリプト。XColumnが依存しているセレクタの有無と、
        /// ページ上の data-testid・ナビゲーションリンクの一覧をJSON文字列で返します。
        /// 個人情報を送らないよう、URLのユーザー名部分は {user} に置換し、
        /// 表示名や投稿本文などのテキストは一切収集しません。
        /// </summary>
        public const string ScriptCollectDomDiagnostics = @"
            (function() {
                const RESERVED = new Set(['home','explore','notifications','messages','i','settings','search',
                    'compose','jobs','premium_sign_up','communities','bookmarks','grok','lists','hashtag','logout']);

                // URLのユーザー名部分をマスクする（/someone/lists → /{user}/lists）
                const maskHref = (h) => {
                    if (!h) return '';
                    try {
                        const u = new URL(h, location.origin);
                        if (u.origin !== location.origin) return u.origin;
                        const p = u.pathname.split('/');
                        if (p[1] && !RESERVED.has(p[1].toLowerCase())) p[1] = '{user}';
                        return p.join('/');
                    } catch (e) { return ''; }
                };
                const q = (s) => { try { return document.querySelectorAll(s).length; } catch (e) { return -1; } };

                // XColumnが現在依存しているセレクタ（0なら新UIで外れている可能性）
                const checks = {
                    bannerHeader:     q('header[role=""banner""]'),
                    mainRole:         q('main[role=""main""]'),
                    primaryColumn:    q('[data-testid=""primaryColumn""]'),
                    sidebarColumn:    q('[data-testid=""sidebarColumn""]'),
                    profileLink:      q('a[data-testid=""AppTabBar_Profile_Link""]'),
                    listsLink:        q('a[data-testid=""AppTabBar_Lists_Link""]'),
                    accountSwitcher:  q('[data-testid=""SideNav_AccountSwitcher_Badge""]'),
                    editListButton:   q('[data-testid=""editListButton""]'),
                    membersLink:      q('a[href$=""/members""]'),
                    backButton:       q('[data-testid=""app-bar-back-button""]'),
                    cellInnerDiv:     q('[data-testid=""cellInnerDiv""]'),
                    tweet:            q('article[data-testid=""tweet""]'),
                    socialContext:    q('[data-testid=""socialContext""]'),
                    videoPlayer:      q('[data-testid=""videoPlayer""]'),

                    // ---- 新Web版（data-testid 無し）でXColumnが依存しているセレクタ ----
                    appFrame:         q('[data-app-frame]'),
                    appFrameNav:      q('[data-app-frame-nav]'),
                    bottomBar:        q('nav[data-bottom-bar]'),
                    cpftTimeline:     q('[data-cpft-timeline]'),
                    timelineItem:     q('[data-cpft-timeline] li[data-index]'),
                    postArticle:      q('[role=""article""][data-href]'),
                    topChrome:        q('main [data-top-chrome]'),
                    listInfo:         q('main div:has(a[href*=""/lists/""][href$=""/subscribers""], a[href*=""/lists/""][href*=""/members""]):not(:has([role=""article""], ul, [data-top-chrome])):not([role=""article""]):not([role=""article""] *)'),
                    pageHeaderStrip:  q('[data-page-header] > div:has(> a[href=""/home""])'),
                    accountMenuBtn:   q('[data-page-header] button:has(.x-avatar)')
                };

                const landmarks = {
                    header: q('header'), nav: q('nav'), main: q('main'), aside: q('aside'),
                    roleBanner: q('[role=""banner""]'), roleNavigation: q('[role=""navigation""]'),
                    roleMain: q('[role=""main""]'), roleComplementary: q('[role=""complementary""]')
                };

                const navLinks = [...document.querySelectorAll('nav a[href], header a[href], aside a[href], [role=""navigation""] a[href]')]
                    .slice(0, 60)
                    .map(a => ({ href: maskHref(a.getAttribute('href')), tid: a.dataset.testid || '' }));

                // testidにユーザー名が含まれる場合（UserAvatar-Container-xxx 等）は {user} に置換
                const names = new Set();
                document.querySelectorAll('a[href]').forEach(a => {
                    const m = (a.getAttribute('href') || '').match(/^\/([A-Za-z0-9_]{4,15})(?:\/|$)/);
                    if (m && !RESERVED.has(m[1].toLowerCase())) names.add(m[1]);
                });
                const maskTid = (t) => {
                    let r = t.replace(/^(UserAvatar-Container-).+$/, '$1{user}');
                    names.forEach(n => { r = r.split(n).join('{user}'); });
                    return r;
                };
                const testids = [...new Set([...document.querySelectorAll('[data-testid]')].map(e => maskTid(e.dataset.testid)))]
                    .filter(t => !/\d{6,}/.test(t))   // ID入りのtestidは除外
                    .slice(0, 400);

                // リストページの構造解析用: main 内の骨組み（タグ・role・data属性名・マスク済みリンク先のみ）。
                // 投稿の中は展開せず、テキスト・ラベル・class は収集しない。
                const mainSkeleton = [];
                const walkS = (el, depth) => {
                    if (mainSkeleton.length >= 150 || depth > 20) return;
                    const tag = el.tagName.toLowerCase();
                    if (['script', 'style', 'svg', 'path', 'noscript'].includes(tag)) return;
                    let s = tag;
                    const role = el.getAttribute('role');
                    if (role) s += '[role=' + role + ']';
                    const da = [...el.attributes].map(a => a.name).filter(n => n.startsWith('data-'));
                    if (da.length) s += '{' + da.join(',') + '}';
                    if (tag === 'a') s += ' href=' + maskHref(el.getAttribute('href'));
                    mainSkeleton.push('  '.repeat(depth) + s);
                    if (role === 'article') return;
                    [...el.children].slice(0, 10).forEach(c => walkS(c, depth + 1));
                };
                const mainEl = document.querySelector('main');
                if (mainEl && location.pathname.indexOf('/lists/') >= 0) walkS(mainEl, 0);

                // XColumnが注入したCSSが存在し、ルールが有効になっているか（CSPやhead書き換えで消えていないか）
                const xcStyle = document.getElementById('xcolumn-custom-style');
                let xcRules = -1;
                try { xcRules = xcStyle && xcStyle.sheet ? xcStyle.sheet.cssRules.length : -1; } catch (e) { xcRules = -2; }

                return JSON.stringify({
                    url: maskHref(location.href),
                    xcolumnStyle: { present: !!xcStyle, inHead: !!(xcStyle && xcStyle.parentNode === document.head), rules: xcRules },
                    reactRoot: !!document.getElementById('react-root'),
                    nextData: !!document.getElementById('__NEXT_DATA__'),
                    bodyClass: (document.body && document.body.className || '').toString().slice(0, 200),
                    checks: checks,
                    mainSkeleton: mainSkeleton,
                    landmarks: landmarks,
                    navLinks: navLinks,
                    testids: testids
                });
            })();
        ";

        /// <summary>動画の自動再生を強力にブロックするスクリプト（直近のユーザー操作がない play() を拒否）。</summary>
        public const string ScriptDisableVideoAutoplay = @"
            (function() {
                if (window.xColumnAutoplayBlocker) return;
                window.xColumnAutoplayBlocker = true;

                const originalPlay = HTMLMediaElement.prototype.play;
                const GRACE_MS = 1000;
                let lastInteraction = 0;

                // ユーザー操作で再生を許可した要素を記憶する。
                // リピート再生・シーク後の再開・一時停止からの復帰は、Xのプレイヤーが
                // seeked 待ちなどを挟んで非同期に play() を呼ぶため、時間猶予だけでは拾えない。
                const approved = new WeakMap();

                function markApproved(media) {
                    if (media) approved.set(media, media.currentSrc || '');
                }

                function isApproved(media) {
                    if (!approved.has(media)) return false;
                    const saved = approved.get(media);
                    const current = media.currentSrc || '';
                    // 初回許可時にsrc未確定だった場合はここで確定させる
                    if (!saved) {
                        if (current) approved.set(media, current);
                        return true;
                    }
                    // srcが変わった＝要素が別の動画に使い回された場合は許可を取り消す
                    if (current && saved !== current) {
                        approved.delete(media);
                        return false;
                    }
                    return true;
                }

                // ユーザーのクリックやキー操作の時刻を記録（押下だけでなく離した時・clickも対象）
                ['mousedown', 'mouseup', 'click', 'pointerdown', 'pointerup',
                 'touchstart', 'touchend', 'keydown', 'keyup'].forEach(evt => {
                    document.addEventListener(evt, () => {
                        lastInteraction = Date.now();
                    }, { capture: true, passive: true });
                });

                // プレイヤー領域を直接操作した場合は、その中の動画を先に許可しておく
                ['pointerdown', 'mousedown', 'click'].forEach(evt => {
                    document.addEventListener(evt, (e) => {
                        const t = e.target;
                        if (!t || !t.closest) return;
                        const holder = t.closest('[data-testid=""videoPlayer""], [data-testid=""videoComponent""], video');
                        if (!holder) return;
                        markApproved(holder.tagName === 'VIDEO' ? holder : holder.querySelector('video'));
                    }, { capture: true, passive: true });
                });

                // play()メソッドを上書き
                HTMLMediaElement.prototype.play = function() {
                    // 一度ユーザー操作で再生した動画は、以後の play() を常に許可する
                    if (isApproved(this)) {
                        return originalPlay.apply(this, arguments);
                    }

                    // ユーザー操作から GRACE_MS 以内の呼び出しなら許可（手動再生）
                    // それ以外（スクロール検知などによる自動再生）はブロック
                    if (Date.now() - lastInteraction < GRACE_MS) {
                        markApproved(this);
                        return originalPlay.apply(this, arguments);
                    }

                    // コンソールにログを残して拒否
                    // console.log('[XColumn] Autoplay blocked:', this);
                    return Promise.reject(new DOMException('Autoplay blocked by XColumn', 'NotAllowedError'));
                };
            })();
        ";

        /// <summary>時刻表示を相対時刻から絶対時刻(yyyy/MM/dd HH:mm)へ変換するスクリプト（即時反映・定期実行・OFF時復元対応）。</summary>
        public const string ScriptAbsoluteTime = @"
            (function() {
                // メインロジック関数を定義
                window.xColumnUpdateAbsTime = function() {
                    const isEnabled = window.xColumnShowAbsoluteTime;

                    function formatTime(isoStr) {
                        const date = new Date(isoStr);
                        if (isNaN(date.getTime())) return null;
                        
                        const year = date.getFullYear();
                        const month = (date.getMonth() + 1).toString().padStart(2, '0');
                        const day = date.getDate().toString().padStart(2, '0');
                        const hours = date.getHours().toString().padStart(2, '0');
                        const minutes = date.getMinutes().toString().padStart(2, '0');
                        
                        return `${year}/${month}/${day} ${hours}:${minutes}`;
                    }

                    document.querySelectorAll('time').forEach(t => {
                        // 【OFFの場合】: 元に戻す処理
                        if (!isEnabled) {
                            // 退避しておいたテキストがあれば戻す
                            if (t.hasAttribute('data-original-text')) {
                                t.innerText = t.getAttribute('data-original-text');
                                t.removeAttribute('data-original-text');
                            }
                            return;
                        }

                        // 【ONの場合】: 絶対時刻に書き換える処理
                        const dt = t.getAttribute('datetime');
                        if (!dt) return;
                        
                        const absText = formatTime(dt);
                        if (!absText) return;

                        // まだ退避していなければ、現在の表示(相対時刻)を属性にバックアップ
                        // (ただし、既に絶対時刻になっている場合はバックアップしない)
                        if (!t.hasAttribute('data-original-text')) {
                            if (t.innerText !== absText) {
                                t.setAttribute('data-original-text', t.innerText);
                            }
                        }

                        // 表示を書き換え
                        if (t.innerText !== absText) {
                             t.innerText = absText;
                        }
                    });
                };

                // 初回注入時のみタイマーをセット
                if (!window.xColumnAbsTimeInit) {
                    window.xColumnAbsTimeInit = true;
                    setInterval(window.xColumnUpdateAbsTime, 1000);
                }

                // 注入直後にも一度実行する
                window.xColumnUpdateAbsTime();
            })();
        ";

        #endregion

        #region Helper Methods

        /// <summary>
        /// 音量を設定するスクリプトを生成します。
        /// </summary>
        /// <param name="volume">音量（0.0～1.0）。</param>
        public static string GetVolumeScript(double volume)
        {
            return $@"
                (function() {{
                    const vol = {volume};
                    document.querySelectorAll('video, audio').forEach(m => m.volume = vol);
                    if (!window.xColumnVolHook) {{
                        window.xColumnVolHook = true;
                        window.addEventListener('play', (e) => {{
                            if(e.target && (e.target.tagName === 'VIDEO' || e.target.tagName === 'AUDIO')) {{
                                e.target.volume = vol;
                            }}
                        }}, true);
                    }}
                }})();
            ";
        }

        /// <summary>
        /// 指定CSSをページに注入するJavaScriptコードを生成します。
        /// </summary>
        /// <param name="cssToInject">注入するCSS文字列。</param>
        public static string GetCssInjectionScript(string cssToInject, string elementId = "xcolumn-custom-style")
        {
            // ※ 空文字は「既存のstyle要素の中身を空にする」用途で使うため、null のときだけ何もしない
            if (cssToInject == null) return "";

            // テンプレートリテラルへ安全に埋め込むためのエスケープ処理（バックスラッシュ・バッククォート・${・改行）
            // ${ をエスケープしないと、カスタムCSSに含まれていた場合にJSの埋め込み式として解釈され、注入全体が失敗する
            string safeCss = cssToInject.Replace("\\", "\\\\").Replace("`", "\\`").Replace("${", "\\${").Replace("\r", "").Replace("\n", " ");

            return $@"
                (function() {{
                    let attempts = 0;
                    function injectXColumnStyle() {{
                        try {{
                            const head = document.head || document.getElementsByTagName('head')[0];
                            if (!head) {{
                                attempts++;
                                if (attempts < 10) setTimeout(injectXColumnStyle, 100);
                                return;
                            }}
                            let style = document.getElementById('{elementId}');
                            if (!style) {{
                                style = document.createElement('style');
                                style.id = '{elementId}';
                                head.appendChild(style);
                            }}
                            style.textContent = `{safeCss}`;
                        }} catch(e) {{ console.error(e); }}
                    }}
                    injectXColumnStyle();
                }})();
            ";
        }

        /// <summary>
        /// NGワードを含むツイートを非表示にするスクリプトを生成します。
        /// </summary>
        /// <param name="ngWords">NGワードのリスト。</param>
        public static string GetNgWordScript(List<string> ngWords)
        {
            if (ngWords == null || ngWords.Count == 0) return "";

            // JSの配列形式に変換
            string wordsJson = JsonSerializer.Serialize(ngWords);

            return $@"
                (function() {{
                    // 最新のNGワードを保持（再実行時は監視を増やさず、単語だけ差し替えて全件を再判定する）
                    window.__xcolumnNgWords = {wordsJson}.map(w => String(w).toLowerCase()).filter(w => w.length > 0);

                    // 投稿1件の単位（セル）
                    //   旧Web版: [data-testid=cellInnerDiv]
                    //   新Web版: 仮想リスト ul[data-virtualized] の li（data-index 付き）
                    const CELL_SELECTOR = '[data-testid=""cellInnerDiv""], ul[data-virtualized] > li[data-index]';

                    // 本文テキストの取得（旧: tweetText / 新: id が -text で終わる要素。引用元の本文も含む）
                    function getText(cell) {{
                        const nodes = cell.querySelectorAll('[data-testid=""tweetText""], [role=""article""] [id$=""-text""]');
                        let text = '';
                        nodes.forEach(n => {{ text += ' ' + (n.innerText || n.textContent || ''); }});
                        return text.toLowerCase();
                    }}

                    function checkAndHide(cell) {{
                        const words = window.__xcolumnNgWords || [];
                        const text = getText(cell);
                        if (!text.trim()) return;   // 本文がまだ描画されていない（後で再判定される）

                        const isNg = words.some(word => text.includes(word));
                        if (isNg) {{
                            if (cell.style.display !== 'none') {{
                                cell.style.display = 'none';
                                cell.setAttribute('data-xcolumn-ng', '1');
                                console.log('[XColumn] Hidden tweet containing NG word.');
                            }}
                        }} else if (cell.getAttribute('data-xcolumn-ng') === '1') {{
                            // NGワードの削除や、仮想リストで別の投稿に入れ替わった場合は表示に戻す
                            cell.style.display = '';
                            cell.removeAttribute('data-xcolumn-ng');
                        }}
                    }}

                    // 既存のツイートをチェック
                    document.querySelectorAll(CELL_SELECTOR).forEach(checkAndHide);

                    // 監視は1つだけ（スクリプトが再実行されても増やさない）
                    if (window.__xcolumnNgObserver) return;

                    // 追加・変更されたノードが属するセルを判定する（新Web版はセルの中身が後から描画されるため）
                    const pending = new Set();
                    let scheduled = false;
                    function enqueue(el) {{
                        const cell = el.closest ? el.closest(CELL_SELECTOR) : null;
                        if (cell) pending.add(cell);
                        if (el.querySelectorAll) el.querySelectorAll(CELL_SELECTOR).forEach(c => pending.add(c));
                        if (!scheduled) {{
                            scheduled = true;
                            requestAnimationFrame(() => {{
                                scheduled = false;
                                const cells = [...pending];
                                pending.clear();
                                cells.forEach(checkAndHide);
                            }});
                        }}
                    }}

                    window.__xcolumnNgObserver = new MutationObserver((mutations) => {{
                        mutations.forEach((mutation) => {{
                            if (mutation.type === 'characterData') {{
                                if (mutation.target.parentElement) enqueue(mutation.target.parentElement);
                                return;
                            }}
                            mutation.addedNodes.forEach((node) => {{
                                if (node.nodeType === 1) enqueue(node);
                                else if (node.nodeType === 3 && node.parentElement) enqueue(node.parentElement);
                            }});
                        }});
                    }});

                    window.__xcolumnNgObserver.observe(document.body, {{ childList: true, subtree: true, characterData: true }});
                }})();
                ";
        }

        #endregion
    }
}