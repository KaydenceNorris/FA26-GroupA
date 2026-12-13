// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

function tablePaging(tableId, searchId, pagerId, pageSize) {
    pageSize = pageSize || 10;
    var table = document.getElementById(tableId);
    var search = document.getElementById(searchId);
    var pager = document.getElementById(pagerId);
    if (!table) return;

    // Real data rows only (skips the "No items yet" row, which has a colspan cell)
    var rows = Array.prototype.filter.call(table.tBodies[0].rows, function (r) {
        return !r.cells[0].hasAttribute('colspan');
    });
    var matches = rows;
    var page = 1;

    function render() {
        var pages = Math.max(1, Math.ceil(matches.length / pageSize));
        if (page > pages) page = pages;

        // show only the rows on the current page
        rows.forEach(function (r) { r.style.display = 'none'; });
        matches.slice((page - 1) * pageSize, page * pageSize)
            .forEach(function (r) { r.style.display = ''; });

        if (!pager) return;
        pager.innerHTML = '';
        if (pages <= 1) return;

        function add(label, target, disabled, active) {
            var li = document.createElement('li');
            li.className = 'page-item' + (disabled ? ' disabled' : '') + (active ? ' active' : '');
            var a = document.createElement('a');
            a.className = 'page-link';
            a.href = '#';
            a.textContent = label;
            a.addEventListener('click', function (e) {
                e.preventDefault();
                if (!disabled) { page = target; render(); }
            });
            li.appendChild(a);
            pager.appendChild(li);
        }

        add('Previous', page - 1, page === 1, false);
        for (var p = 1; p <= pages; p++) {
            if (p === 1 || p === pages || Math.abs(p - page) <= 2)
                add(String(p), p, false, p === page);
        }
        add('Next', page + 1, page === pages, false);
    }

    if (search) {
        search.addEventListener('input', function () {
            var q = search.value.trim().toLowerCase();
            matches = rows.filter(function (r) {
                return r.textContent.toLowerCase().indexOf(q) !== -1;
            });
            page = 1;
            render();
        });
    }

    render();
}