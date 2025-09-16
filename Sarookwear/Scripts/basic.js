jQuery(document).ready(function ($) {

    $('#price_filter').val('0-500');
    $("#price_slider").slider({
        range: true,
        min: 0,
        max: 300000,
        values: [0, 300000],
        step: 5,
        slide: function (event, ui) {
            $("#price_range_label").html(ui.values[0] + 'تومان' + ui.values[1] + ' - تومان');
            $('#price_filter').val(ui.values[0] + '-' + ui.values[1]).trigger('change');
        }
    });

    $('#status :checkbox').prop('checked', true);

    var actionUrl = '/Products/List'
    $.getJSON(actionUrl, function (services) {
        var FJS = FilterJS(services, "#service_list", {
            template: '#template',
            criterias: [
              { field: 'newPrice', ele: '#price_filter', type: 'range' },
              { field: 'status', ele: '#status :checkbox' }
            ],
            search: { ele: '#search_box' }
        });
       
    });
   

});
