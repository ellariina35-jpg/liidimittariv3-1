const selector = "time[data-client-local-time]";

function formatLocalTime(element) {
    const date = new Date(element.dateTime);
    if (Number.isNaN(date.getTime())) {
        return;
    }

    element.textContent = new Intl.DateTimeFormat(element.dataset.locale || navigator.language, {
        dateStyle: "short",
        timeStyle: element.dataset.timeStyle || "short"
    }).format(date);
}

function processNode(node) {
    if (!(node instanceof Element)) {
        return;
    }

    if (node.matches(selector)) {
        formatLocalTime(node);
    }

    node.querySelectorAll(selector).forEach(formatLocalTime);
}

processNode(document.documentElement);

new MutationObserver(records => {
    for (const record of records) {
        if (record.type === "attributes") {
            processNode(record.target);
        } else {
            record.addedNodes.forEach(processNode);
        }
    }
}).observe(document.documentElement, {
    subtree: true,
    childList: true,
    attributes: true,
    attributeFilter: ["datetime", "data-locale", "data-time-style"]
});
