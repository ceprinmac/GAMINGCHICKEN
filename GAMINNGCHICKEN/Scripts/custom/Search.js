$(function () {
    $('#searchForm').on('submit', function (e) {
        e.preventDefault();
        var url = $(this).attr('action');
        var data = $(this).serialize();

        $.get(url, data, function (html) {
            // If your action returns a partial view for the <dl> only:
            // $('#dataDlContainer').html(html);
            // Or if you return JSON:
            // renderDl(jsonData);
        });
    });
});