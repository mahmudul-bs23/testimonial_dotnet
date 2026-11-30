// Generic "copy to clipboard": <button data-copy-target="#someInputOrTextarea">.
// Shows "Copied!" on the button for a moment. Falls back to execCommand when the
// async clipboard API is unavailable (e.g. plain http on a non-localhost host).
document.addEventListener('click', function (event) {
    var button = event.target.closest('button[data-copy-target]');
    if (!button) return;

    var field = document.querySelector(button.getAttribute('data-copy-target'));
    if (!field) return;

    function showCopied() {
        if (button.dataset.copying) return;
        button.dataset.copying = '1';
        var original = button.innerHTML;
        button.textContent = 'Copied!';
        setTimeout(function () {
            button.innerHTML = original;
            delete button.dataset.copying;
        }, 2000);
    }

    function fallbackCopy() {
        field.focus();
        field.select();
        try {
            if (document.execCommand('copy')) showCopied();
        } catch (e) { /* user can still copy the selected text manually */ }
    }

    if (navigator.clipboard && window.isSecureContext) {
        navigator.clipboard.writeText(field.value).then(showCopied, fallbackCopy);
    } else {
        fallbackCopy();
    }
});
