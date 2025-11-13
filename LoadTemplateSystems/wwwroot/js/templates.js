// (This file is optional — you can keep inline scripts in Edit.cshtml)
function openModal() { $('#addModal').show(); }
function closeModal() { $('#addModal').hide(); }
function filterModal() {
    var term = $('#modalSearch').val().toLowerCase();
    $('#skuListBody tr').each(function () {
        var code = $(this).find('td:nth-child(2)').text().toLowerCase();
        var name = $(this).find('td:nth-child(3)').text().toLowerCase();
        $(this).toggle(!term || code.indexOf(term) !== -1 || name.indexOf(term) !== -1);
    });
}
