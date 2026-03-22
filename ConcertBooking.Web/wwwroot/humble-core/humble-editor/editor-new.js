import {
    ClassicEditor,
    Undo,
    Essentials,
    Paragraph,
    Heading,
    Bold,
    Italic,
    Strikethrough,
    Subscript,
    Superscript,
    Code,
    CodeBlock,
    Link,
    Image,
    ImageCaption,
    ImageResize,
    ImageStyle,
    ImageToolbar,
    LinkImage,
    BlockQuote,
    Alignment,
    List,
    TodoList,
    Indent,
    Font,
    Fullscreen,
    Autoformat,
    SourceEditing,
    ImageInsert
    
} from 'ckeditor5';



ClassicEditor.create(document.querySelector('#editor'), {
    licenseKey: 'GPL',
    toolbar: {
        items: [
            'sourceEditing',
            '|',
            'fullscreen',
            '|',
            'undo',
            'redo',
            '|',
            'heading',
            'paragraph',        
            'bold',
            'italic',
            'strikethrough',
            'subscript',
            'superscript',
            'code',
            '|',
            'link',
            'blockQuote',
            'codeBlock',
            '|',
            'alignment',
            '|',
            'bulletedList',
            'numberedList',
            'todoList',
            'outdent',
            'indent',
   
                  
            '|',
            'fontfamily',
            'fontsize',
            'fontColor',
            'fontBackgroundColor',
            '|',
            'insertImage',

        ],        
        shouldNotGroupWhenFull: true
    },
    image: {
        toolbar: [
            'imageStyle:block',
            'imageStyle:side',
            '|',
            'toggleImageCaption',
            'imageTextAlternative',
            '|',
            'linkImage'
        ],
    },

    plugins: [    
        Undo,
        Essentials,
        Paragraph,
        Heading,
        Bold,
        Italic,
        Strikethrough,
        Subscript,
        Superscript,
        Code,
        CodeBlock,
        Link,

        Image,
        ImageToolbar,
        ImageCaption,
        ImageStyle,
        ImageResize,
        LinkImage,
        
        BlockQuote,
        Alignment,
        List,
        TodoList,
        Indent,
        Font,
        Fullscreen,
        Autoformat,
        SourceEditing,
        ImageInsert
      
    ],
    menuBar: {
        isVisible: true
    }
    , fullscreen: {
        menuBar: {
            isVisible: false
        }
    }

})

window.hubleEditorCommon = {
    init: () => {
    }
}







//function normalizeBulletedParasInsideTd(html) {
//    // Fast bailout: nothing to do if there's no table cell
//    if (!/<t[dh][\s>]/i.test(html) || !/<p[\s>]/i.test(html)) return html;

//    let doc;
//    try {
//        const parser = new DOMParser();
//        doc = parser.parseFromString(html, 'text/html');
//    } catch {
//        // If DOMParser is unavailable, return original HTML
//        return html;
//    }

//    const cells = doc.querySelectorAll('td, th');
//    if (!cells.length) return html;

//    cells.forEach(cell => {
//        const nodes = Array.from(cell.childNodes);
//        let buffer = [];

//        const flushAsList = () => {
//            if (!buffer.length) return;

//            const ordered = isOrdered(buffer[0]);
//            const list = doc.createElement(ordered ? 'ol' : 'ul');

//            // Create a marker to retain insertion point
//            const anchor = buffer[0];
//            const marker = doc.createTextNode('');
//            cell.insertBefore(marker, anchor);

//            for (const p of buffer) {
//                const li = doc.createElement('li');
//                stripListPrefixInPlace(p);
//                moveChildren(p, li);
//                list.appendChild(li);
//                p.remove();
//            }

//            cell.insertBefore(list, marker);
//            marker.remove();
//            buffer = [];
//        };

//        for (const n of nodes) {
//            if (isListParagraph(n)) {
//                buffer.push(n);
//            } else {
//                flushAsList();
//            }
//        }
//        flushAsList();
//    });

//    return doc.body.innerHTML;

//    // ---------- helpers ----------

//    function isListParagraph(node) {
//        if (!node || node.nodeType !== 1 || node.nodeName !== 'P') return false;

//        const cls = (node.getAttribute('class') || '').toLowerCase();
//        const style = (node.getAttribute('style') || '').toLowerCase();
//        const text = getText(node).trim();

//        // Word signals
//        const wordy = cls.includes('msolistparagraph') || style.includes('mso-list');

//        // Visual bullets / numbers
//        const bullet = /^[\u2022\u00B7\-•]\s+/.test(text); // •, ·, -, etc.
//        const numbered = /^(\(?[0-9a-z]+\)|[0-9a-z]+[.)])\s+/i.test(text); // "1.", "a)", "(i)", etc.

//        return wordy || bullet || numbered;
//    }

//    function isOrdered(node) {
//        const text = getText(node).trim();
//        return /^(\(?[0-9a-z]+\)|[0-9a-z]+[.)])\s+/i.test(text);
//    }

//    function stripListPrefixInPlace(p) {
//        // Remove classic Word artifact spans at the start: mso-list:ignore or symbol fonts
//        const isBulletGlyph = (txt) => /^[\u2022\u00B7\u25E6\u25AA\u25AB\u2212\u2013\u2014\*\u25CF\u25CBo]+$/i.test(txt.trim());
//        const looksSymbolFont = (el) => {
//            const st = (el.getAttribute('style') || '').toLowerCase();
//            const ff = /font-family\s*:\s*([^;]+)/.exec(st)?.[1] || '';
//            return /symbol|wingdings/i.test(ff);
//        };
//        const isMsoIgnore = (el) => ((el.getAttribute('style') || '').toLowerCase()).includes('mso-list:ignore');

//        // Eat leading bullet/number artifacts across element/text boundaries.
//        const eatLeadingArtifacts = () => {
//            let changed = false;
//            // Loop while the first node is a known artifact (span or text)
//            while (p.firstChild) {
//                const n = p.firstChild;

//                // 1) Leading span artifacts
//                if (n.nodeType === 1 && n.nodeName === 'SPAN') {
//                    const text = (n.textContent || '').replace(/\s+/g, ' ');
//                    if (isMsoIgnore(n) || looksSymbolFont(n) && isBulletGlyph(text)) {
//                        p.removeChild(n);
//                        // Also drop an immediate whitespace/tab node after it, if any
//                        if (p.firstChild && p.firstChild.nodeType === 3 && /^[\s\u00A0\u0009\u2003\u2002]+$/.test(p.firstChild.data)) {
//                            p.removeChild(p.firstChild);
//                        }
//                        changed = true;
//                        continue;
//                    }
//                    // Empty/whitespace-only span at the very start
//                    if (/^[\s\u00A0]*$/.test(text)) {
//                        p.removeChild(n);
//                        changed = true;
//                        continue;
//                    }
//                }

//                // 2) Leading text node with bullet/number marker
//                if (n.nodeType === 3) {
//                    const original = n.data;

//                    // Normalize spaces (tabs/NBSP → space) for regex, but preserve actual data when slicing.
//                    const norm = original.replace(/\u00A0|\u0009|\u2003|\u2002/g, ' ');

//                    // Remove bullets like "• " "· " "◦ " "▪ " "*" etc.
//                    let m = /^([\u2022\u00B7\u25E6\u25AA\u25AB\u2212\u2013\u2014\*\u25CF\u25CBo]+)\s+/.exec(norm);
//                    if (m) {
//                        n.data = original.slice(m[0].length);
//                        changed = true;
//                        // Keep looping in case there are multiple artifacts
//                        continue;
//                    }

//                    // Remove numbering like "1. ", "a) ", "(i) ", "iv. "
//                    m = /^(\(?[0-9ivxlcdm]+[a-z]*\)?[.)]|\(?[a-z]\)?[.)])\s+/i.exec(norm);
//                    if (m) {
//                        n.data = original.slice(m[0].length);
//                        changed = true;
//                        continue;
//                    }

//                    // No more artifacts to eat.
//                    break;
//                }

//                // 3) Leading empty nodes (e.g., comments or empty spans)
//                if (n.nodeType === 8 /* comment */) {
//                    p.removeChild(n);
//                    changed = true;
//                    continue;
//                }

//                // If it's some other element and not an artifact, stop.
//                break;
//            }
//            return changed;
//        };

//        // Try a few passes in case artifacts come in layers
//        for (let i = 0; i < 3; i++) {
//            if (!eatLeadingArtifacts()) break;
//        }
//    }


//    function moveChildren(from, to) {
//        while (from.firstChild) to.appendChild(from.firstChild);
//    }

//    function getText(el) {
//        return (el.textContent || '').replace(/\s+/g, ' ');
//    }
//}


window.acwEditorCommon = {
    init: function (selector = '#editor', initialContent = '') {
        ClassicEditor.create(document.querySelector(selector), {
            ...editorConfig,
            enterMode: 'BR',   // pressing Enter inserts <br> instead of <p>
            shiftEnterMode: 'BR',
            initialData: initialContent
        })
            .then(editor => {
                this.editorMain = editor;
                // Word Count display
                const wordCount = editor.plugins.get('WordCount');
                const wordCountContainer = document.querySelector('#editor-word-count');
                if (wordCount && wordCountContainer) {
                    wordCountContainer.appendChild(wordCount.wordCountContainer);
                }
                this.startAutoSave();
                this.loadEditorContent();
                setInterval(() => {
                    this.saveToLocal();
                }, 6000);
                editor.editing.view.document.on('paste', (evt, data) => {
                    let html = data.dataTransfer.getData('text/html');
                    if (html) {

                        html = normalizeBulletedParasInsideTd(html);

                        // Remove clipboard markers
                        html = html.replace(/<!--StartFragment-->/gi, '')
                            .replace(/<!--EndFragment-->/gi, '');
                        // Parse HTML into DOM
                        const parser = new DOMParser();
                        const doc = parser.parseFromString(html, 'text/html');
                        // Remove <style> tags if any
                        doc.querySelectorAll('style').forEach(el => el.remove());
                        // ✅ Remove all attributes from all elements
                        doc.querySelectorAll('*').forEach(el => {
                            [...el.attributes].forEach(attr => el.removeAttribute(attr.name));
                        });
                        // Get cleaned body content
                        html = doc.body.innerHTML;
                        evt.stop();
                        editor.model.change(writer => {
                            // Convert cleaned HTML → View
                            const viewFragment = editor.data.processor.toView(html);
                            // Convert View → Model
                            const modelFragment = editor.data.toModel(viewFragment);

                            // Insert into the current selection (replaces it if text is selected)
                            editor.model.insertContent(modelFragment, editor.model.document.selection);
                        });
                    }
                });
                console.log('Editor initialized');
            })
            .catch(error => {
                console.error('Editor init failed:', error);
            });
    },







    //end init 

    getContent: function () {
        if (this.editorMain) {
            let html = this.cleanMarkedContent(this.editorMain.getData());
            return html.includes('ck_editor_dynamic_content')
                ? html
                : `<div class="tab-content" id="myTabContent">
               <div class="ck_editor_dynamic_content rd-main mt-3">${html}</div>
           </div>`;
        }
        console.warn('Editor not initialized');
        return '';
    },
    //en

    getNormalizedContent: function () {
        const rawHtml = this.getContent();
        const tmp = document.createElement('DIV');
        tmp.innerHTML = rawHtml;
        let text = tmp.textContent || tmp.innerText || "";
        text = text.replace(/\u00A0/g, ' ').trim();
        text = text.replace(/\s+/g, ' ');
        return text;
    },
    //en//
    setContent: function (html) {
        if (this.editorMain) {
            const cleaned = this.cleanMarkedContent(html);
            this.editorMain.setData(cleaned);
        } else {
            console.warn('Editor not initialized');
        }
    },

    destroy: function () {
        if (this.editorMain) {
            this.editorMain.destroy().then(() => {
                this.editorMain = null;
                console.log('Editor destroyed');
            });
        }
    },
    autoSave: async function () {
        let allChartsJson = "";
        if (window.allLineChartsData && Object.keys(window.allLineChartsData).length > 0) {
            allChartsJson = JSON.stringify(window.allLineChartsData);
        }
        var Options = {
            ReportId: $("#hdnReportId").val(),
            Content: acwEditorCommon.getContent(),
            AllChartsJson: allChartsJson
        };
        await AjaxCallWithResponse("/Report/FncUpdateReportContentFile", Options, "post");
    },
    startAutoSave: function () {
        // Clear existing interval if any
        if (this.autosaveIntervalId) {
            clearInterval(this.autosaveIntervalId);
        }

        // Save every 60,000 ms = 1 minute
        this.autosaveIntervalId = setInterval(() => {
            this.autoSave();
            this.saveToLocal();
        }, 60000); // 60000 ms = 1 minute
    },
    loadEditorContent: async function () {
        const reportId = $("#hdnReportId").val();
        const localKey = "acw-imarc-autosave-" + reportId;
        const Options = { ReportId: reportId };
        var response = await AjaxCallWithResponse("/Report/GetLatestReportContent", Options, "post");
        if (response.responseModel.isSuccess) {
            // Parse local storage timestamp
            let localTimestamp = 0;
            let localDataRaw = localStorage.getItem(localKey);
            if (localDataRaw) {
                try {
                    const parsed = JSON.parse(localDataRaw);
                    const ts = parsed?.timestamp;
                    if (typeof ts === "number" && !isNaN(ts)) {
                        localTimestamp = ts;
                    } else if (typeof ts === "string") {
                        const parsedTs = parseInt(ts, 10);
                        if (!isNaN(parsedTs)) localTimestamp = parsedTs;
                    }
                } catch {
                    localTimestamp = 0;
                }
            }
            // Parse server timestamp (milliseconds since epoch)
            let serverTimestamp = 0;
            if (response.responseModel.lastModified) {
                const parsedDate = new Date(response.responseModel.lastModified);
                if (!isNaN(parsedDate)) {
                    serverTimestamp = parsedDate.getTime();
                }
            }
            // Compare timestamps and load content accordingly
            if (localTimestamp > serverTimestamp && localDataRaw) {
                // Load from localStorage
                this.setContentFromLocalStorage(localKey);
            } else {
                // Load from server response
                this.setContent(response.responseModel.data);
            }
        }
        else {
            this.setContentFromLocalStorage(localKey);
        }
    },
    saveToLocal: function () {
        const normalizedText = this.getNormalizedContent();
        if (normalizedText.length > 0) {
            const content = this.getContent();
            const timestamp = Date.now();
            localStorage.setItem("acw-imarc-autosave-" + $("#hdnReportId").val(), JSON.stringify({ content, timestamp }));
        }
    },
    setContentFromLocalStorage: function (localKey) {
        const localDataRaw = localStorage.getItem(localKey);
        if (!localDataRaw) return false;

        try {
            const parsed = JSON.parse(localDataRaw);
            const localContent = parsed?.content ?? "";
            if (localContent.length > 0) {
                this.setContent(localContent);

            }
        } catch (e) {
            console.warn("Error parsing local storage content:", e);
        }
    },

    cleanMarkedContent: function (html) {
        return html.replace(/<mark[^>]*>(.*?)<\/mark>/gi, '$1');
    },
};