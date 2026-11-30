
(function () {

    let translations = {};
    let currentLanguage = "en";

    // Remember original text
    const originalTexts = new WeakMap();
    const originalAttributes = new WeakMap();

    async function loadTranslations() {

        try {

            const url =
                document.body.getAttribute("data-translations-url");

            const response = await fetch(url);

            if (!response.ok) {
                throw new Error("Translation JSON could not load");
            }

            translations = await response.json();

            translatePage();

            console.log("Translations loaded successfully");

        }
        catch (error) {

            console.error("Translation error:", error);

        }
    }

    function translatePage() {

        const walker = document.createTreeWalker(
            document.body,
            NodeFilter.SHOW_TEXT
        );

        const nodes = [];

        while (walker.nextNode()) {
            nodes.push(walker.currentNode);
        }

        nodes.forEach(function (node) {

            if (!node.parentElement.closest(
                "script, style, noscript"
            )) {

                if (!originalTexts.has(node)) {
                    originalTexts.set(node, node.nodeValue);
                }

                const original = originalTexts.get(node);
                const key = original.trim();

                const translated =
                    translations[key]?.[currentLanguage];

                if (currentLanguage === "en") {
                    node.nodeValue = original;
                }
                else if (translated) {
                    node.nodeValue =
                        original.replace(key, translated);
                }
                else {
                    node.nodeValue = original;
                }
            }

        });

        // Translate placeholders and titles
        document.querySelectorAll(
            "input[placeholder], textarea[placeholder], [title]"
        ).forEach(function (element) {

            ["placeholder", "title"].forEach(function (attribute) {

                const value = element.getAttribute(attribute);

                if (!originalAttributes.has(element)) {
                    originalAttributes.set(element, {});
                }

                const saved = originalAttributes.get(element);

                if (saved[attribute] === undefined) {
                    saved[attribute] = value;
                }

                const original = saved[attribute];

                element.setAttribute(
                    attribute,
                    currentLanguage === "en"
                        ? original
                        : (translations[original]?.[currentLanguage]
                            || original)
                );

            });

        });

    }

    window.changeWebsiteLanguage = function (language) {

        currentLanguage = language;

        translatePage();

    };

    document.addEventListener("DOMContentLoaded", function () {

        currentLanguage =
            document.body.getAttribute("data-language") || "en";

        loadTranslations();

    });

})();
