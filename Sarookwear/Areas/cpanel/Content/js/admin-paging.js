
$(document).on('click', ".table-responsive th,#dtable .d-column li", function () {

    $('#orderColumn').val($(this).attr('data-col'));
    $(".table-responsive th").find('i').remove();
    var getCondition = $(document).find('#GridOrderCodition').val();

    if (getCondition == 1) {
        $('#GridOrderCodition').val(2);
        $(this).append('<i class="fal fa-chevron-down"></i>');
    }
    else {
        $('#GridOrderCodition').val(1);
        $(this).append('<i class="fal fa-chevron-up"></i>');
    }
    LoadList();
   
});


//Change Item in per page
$(document).on("change", ".page-size-holder", function () {
    LoadList();
});


$('.popup_list_form').submit(function (e) {
    e.preventDefault();
    _gridListUrl = _url;
    return false;
    
});

//Search in List

//Search in List
$(document).on("keyup", "#list-form .search_text", function () {
    if (event.keyCode === 13) {
        event.preventDefault();
        LoadList();
    }
})

//var interval = 0;
//$(document).on("input", "#list-form .search_text", function () {
//    //clearTimeout(interval);
//    //interval = setTimeout(function () {
//    //    LoadList();
//    //}, 500)
//    if (event.keyCode === 13) {
//        event.preventDefault();
//        LoadList();
//    }

//})

//Change Page
$(document).on("click", "#list-form .pagination li a", function () {
    $('#pageNO').val($(this).attr('data-no'));
  
    LoadList();
})
//Load Grid List

$('#page-container').append(
                   '<div class="loader outer" style="display: none">' +
                        '<div class="middle">' +
                            '<div class="inner">' +
                         '<img src="/Content/Images/loading.gif" width="50" /> <span>در حال بارگذاری...</span></div>' +
                    '</div>' +
        '</div>' +
       '</div>'
           );

function LoadList() {
    if (_url!=undefined) {
        return;
    }
    console.log("@@@", _url, _gridListUrl)
    jQuery.ajax({
        url: '/cpanel/' + _gridListUrl,
        type: 'post',
        data: $('#list-form').serialize(),
        beforeSend: function () {
            $(document.body).find('table').fadeOut();
            $(document).find('#list-form').addClass('disabled-form');
            $(document).find('.loader').fadeIn(400);
        },
        success: function (result) {
            if (result.Count > 0) {
                $('.List').html(result.List);
                
            }
            else {
                $('.List').html('<h5 class="notfound">اطلاعاتی در سیستم موجود نیست</h5>');
            }
            $('.pages').html(result.Paging);
            $(document).find('#list-form').removeClass('disabled-form');
            $(document).find('.loader').fadeOut(400);

            Localize();
            SetOrderableFiled();
            //JsBarcode(".barcode").init();
        }
    });
    //('fadeOut', function () {
    //});

}