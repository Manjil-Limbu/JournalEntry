window.textareaHelper = {
    updateContent: function (textareaId, newContent) {
        const textarea = document.getElementById(textareaId);
        if (textarea) {
            textarea.value = newContent;
            // Trigger change event
            textarea.dispatchEvent(new Event('change', { bubbles: true }));
            // Keep focus on textarea
            textarea.focus();
        }
    },

    insertAtCursor: function (textareaId, textToInsert) {
        const textarea = document.getElementById(textareaId);
        if (!textarea) return;

        const start = textarea.selectionStart;
        const end = textarea.selectionEnd;
        const text = textarea.value;

        // Insert text at cursor position
        const before = text.substring(0, start);
        const after = text.substring(end, text.length);
        textarea.value = before + textToInsert + after;

        // Set cursor position after inserted text
        const newPos = start + textToInsert.length;
        textarea.selectionStart = newPos;
        textarea.selectionEnd = newPos;

        // Trigger change event
        textarea.dispatchEvent(new Event('input', { bubbles: true }));
        textarea.focus();

        return textarea.value;
    }
};
