// Hỏi lại trước thao tác không hoàn tác được
document.addEventListener("submit", function (e) {
    var message = e.target.getAttribute("data-confirm");
    if (message && !confirm(message)) {
        e.preventDefault();
    }
});

// Ẩn hiện ô nhập theo lựa chọn, ví dụ data-show-when="Role=Operator"
function updateConditionalFields() {
    document.querySelectorAll("[data-show-when]").forEach(function (el) {
        var rule = el.getAttribute("data-show-when").split("=");
        var input = document.querySelector("[name='" + rule[0] + "']");
        el.classList.toggle("d-none", !input || input.value !== rule[1]);
    });
}

document.addEventListener("change", updateConditionalFields);
updateConditionalFields();

// Thêm, bớt dòng phụ tùng
(function () {
    var body = document.getElementById("partLines");
    if (!body) {
        return;
    }

    var template = document.getElementById("partLineTemplate");
    var form = $(body).closest("form");

    function refresh() {
        body.querySelectorAll("tr").forEach(function (row, i) {
            row.querySelectorAll("[name], [data-valmsg-for]").forEach(function (el) {
                ["name", "data-valmsg-for"].forEach(function (attr) {
                    var value = el.getAttribute(attr);
                    if (value) {
                        el.setAttribute(attr, value.replace(/Lines\[\d+\]/, "Lines[" + i + "]"));
                    }
                });
            });
        });

        form.off(".validate").removeData("validator").removeData("unobtrusiveValidation");
        $.validator.unobtrusive.parse(form);
    }

    document.getElementById("addPartLine").addEventListener("click", function () {
        body.appendChild(template.content.cloneNode(true));
        refresh();
    });

    body.addEventListener("click", function (e) {
        if (e.target.matches(".remove-line")) {
            e.target.closest("tr").remove();
            refresh();
        }
    });
})();
