// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

$(function () {
    $(".mobile-number").on("keydown", function (event) {
        const allowedKeys = [
            "Backspace", "Delete", "Tab", "Escape",
            "ArrowLeft", "ArrowRight", "ArrowUp", "ArrowDown", "Home", "End", "Enter"
        ];

        if (event.isComposing || event.key === "Unidentified" ||
            allowedKeys.includes(event.key) || event.ctrlKey || event.metaKey || event.altKey) {
            return;
        }

        const selectedLength = this.selectionEnd - this.selectionStart;
        const lengthAfterReplacingSelection = this.value.length - selectedLength;
        if (!/^\d$/.test(event.key) || lengthAfterReplacingSelection >= 10) {
            event.preventDefault();
        }
    });

    $(document).on("click", 'input[type="date"]', function (event) {
        const pickerButtonWidth = 40;
        const clickedOutsidePickerButton =
            event.clientX < this.getBoundingClientRect().right - pickerButtonWidth;

        if (clickedOutsidePickerButton && typeof this.showPicker === "function") {
            this.showPicker();
        }
    });

    $(".student-form").on("keydown", ":input", function (event) {
        if (event.key !== "Enter" || this.tagName === "TEXTAREA" || this.type === "submit") {
            return;
        }

        const form = $(this).closest(".student-form");
        const validator = form.data("validator");
        if (!validator) {
            return;
        }

        event.preventDefault();
        validator.element(this);

        const fields = form.find(":input:visible:enabled")
            .not(":button, [type=submit], [type=hidden], [type=reset]");
        let currentIndex = fields.index(this);

        if (this.type === "radio") {
            while (currentIndex + 1 < fields.length &&
                   fields.get(currentIndex + 1).name === this.name) {
                currentIndex++;
            }
        }

        const nextField = fields.get(currentIndex + 1);
        if (nextField) {
            nextField.focus();
        } else {
            form.find(":submit:visible:enabled").first().focus();
        }
    });
});
