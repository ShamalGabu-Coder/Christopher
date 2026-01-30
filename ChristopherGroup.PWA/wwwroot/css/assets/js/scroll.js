
window.getScrollHeight = (element) => {
    return element.scrollHeight;
};

window.getScrollTop = (element) => {
    return element.scrollTop;
};

window.getClientHeight = (element) => {
    return element.clientHeight;
};

window.isAtBottom = (element) => {
    let scrollHeight = Document.body.scrollHeight;
    let scrollTop = Document.body.scrollTop;
    let clientHeight = Document.body.clientHeight;
    return scrollHeight - scrollTop - 10 <= clientHeight;
};

function registerBodyScrollHandler(dotNetObject) {
    document.body.onscroll = function () {
        if ((window.innerHeight + window.scrollY + 20) >= document.body.offsetHeight) {
            dotNetObject.invokeMethodAsync('OnScroll');
        }
    };
}
function removeBodyScrollHandler() {
    document.body.onscroll = null;
}