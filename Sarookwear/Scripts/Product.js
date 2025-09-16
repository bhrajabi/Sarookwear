
$('#chkAvilable').change(function () {

    if ($(this).is(":checked")) {

        $('.filters').append('  <li id="Status-1"><span>موجود</span><span class="closemin" data-id="Status-1">×</span></li>');

        AddFilter("/Status-" + 1);
    }
    else {
        $('#Status-1').remove();
        RemoveFilter("/Status-" + 1);
    }

})

function AddFilter(s) {

    window.location.hash = window.location.hash.replace(s, '');

    window.location.hash += s;

    $('#SearcheUrl').val(window.location.href);

    $('#AjaxProductForm').submit();
}

function RemoveFilter(s) {

    window.location.hash = window.location.hash.replace(s, '');

    $('#SearcheUrl').val(window.location.href);

    $('#AjaxProductForm').submit();

}

$('.manufacture').change(function () {

    var Id = $(this).attr('data-id');
    var Name = $(this).attr('name');

    if ($(this).is(":checked")) {

        AddFilter("/Company-" + Id);

        $('.filters').append('  <li id="Company-' + Id + '"><span>' + Name + '</span><span class="closemin" data-id="Company-' + Id + '">×</span></li>');
    }
    else {
        $('#Company-' + Id).remove();
        RemoveFilter("/Company-" + Id);

    }
})

$('.model').change(function () {

    var Id = $(this).attr('data-id');
    var Name = $(this).attr('name');

    if ($(this).is(":checked")) {

        AddFilter("/model-" + Id);

        $('.filters').append('  <li id="model-' + Id + '"><span>' + Name + '</span><span class="closemin" data-id="model-' + Id + '">×</span></li>');
    }
    else {
        $('#model-' + Id).remove();
        RemoveFilter("/model-" + Id);

    }
})

$('.type').change(function () {

    var Id = $(this).attr('data-id');
    var Name = $(this).attr('name');

    if ($(this).is(":checked")) {

        AddFilter("/type-" + Id);

        $('.filters').append('  <li id="type-' + Id + '"><span>' + Name + '</span><span class="closemin" data-id="type-' + Id + '">×</span></li>');
    }
    else {
        $('#type-' + Id).remove();
        RemoveFilter("/type-" + Id);

    }
})

$('.chanel').change(function () {

    var Id = $(this).attr('data-id');
    var Name = $(this).attr('name');

    if ($(this).is(":checked")) {

        AddFilter("/chanel-" + Id);

        $('.filters').append('  <li id="chanel-' + Id + '"><span>' + Name + '</span><span class="closemin" data-id="chanel-' + Id + '">×</span></li>');
    }
    else {
        $('#chanel-' + Id).remove();
        RemoveFilter("/chanel-" + Id);

    }
})

$('.colorItem').change(function () {

    var Id = $(this).attr('data-id');
    var Name = $(this).attr('name');

    if ($(this).is(":checked")) {

        AddFilter("/Color-" + Id);

        $('.filters').append('  <li id="Color-' + Id + '"><span>' + Name + '</span><span class="closemin" data-id="Color-' + Id + '">×</span></li>');

    }
    else {
        $('#Color-' + Id).remove();
        RemoveFilter("/Color-" + Id);
    }
})

$('.CategoryItem').change(function () {
    var Id = $(this).attr('data-id');
    var Name = $(this).attr('name');

    if ($(this).is(":checked")) {

        if (Name != undefined) {
            $('.filters').append('<li id="Category-' + Id + '"><span>' + Name + '</span><span class="closemin" data-id="Category-' + Id + '">×</span></li>');
            AddFilter("/Category-" + Id);
        }

    }
    else {
        $('#Category-' + Id).remove();
        RemoveFilter("/Category-" + Id);
    }

    $('html, body').animate({
        scrollTop: $(".ListHeader").offset().top
    }, 1000, "easeInOutCirc");
    return false;
})

var minPrice = 0, maxValue = 0, MaxPrice = 0, stepNumber = 0;

function OnComplate(a) {

    $('*').removeClass('wait');

    $('.product-filter-ctrl').show();

    var number = $('#ProductItemsList').attr('data-id');

    if (number != undefined) {
        $('#productNumber').html(number);
    }
    //Paging

    // $('.Paging').append('<li><a href="javascript:void(0);" class="NextPage ">صفحه بعد</a></li>');

    var pageNumber = $('#pageIndex').attr('value');

    var url = document.location.href.split('#');

    var SearchId = 1;

    if (url.length > 1) {

        var urlFilters = url[1].split('/');

        for (var i = 0; i < urlFilters.length; i++) {

            if (urlFilters[i] != "") {

                var SearchItem = urlFilters[i].split('-');
                var SearchString = SearchItem[0];

                if (SearchString == "PageNo") {
                    SearchId = SearchItem[1];
                }
            }
        }
    }
    if (pageNumber > 1)
        for (i = 1; i <= pageNumber; i++) {
            if (i != SearchId)
                $('.Paging').append(

                                '<li class="pages">' +
                                    '<a class="pageItem" href="javascript:void(0);" data-id="' + i + '" data-page="PageNo-' + i + '" id="page-' + i + '">' + i + '</a>' +
                                '</li>'
                           );
            if (i == SearchId)
                $('.Paging').append(

                               '<li class="pages">' +
                                   '<a class="pageItem current" href="javascript:void(0);" data-id="' + i + '" data-page="PageNo-' + i + '" id="page-' + i + '">' + i + '</a>' +
                               '</li>'
                          );
        }

    // $('.Paging').append('<li><a href="javascript:void(0);" data-id="1" class="PrevPage current" id="PrevPage">صفحه قبل</a></li>');

    //End Paging

    var number = $('#PageNumber').attr('value');

    $('.filter-box .filterItems li input[type="checkbox"]').css('pointer-events', 'painted');
    $('#chkAvilable').prop("disabled", false);
    $('#SortCondition').prop("disabled", false);
    $('#SortBy').prop("disabled", false);
    $('#PageItemCount').prop("disabled", false);
    $('.closemin').css('pointer-events', 'painted');
    $('#search').prop("disabled", false);
    $('#slider-3').css('pointer-events', 'painted');

    MaxPrice = $('.MaxPrice').attr('value');
    stepNumber = $('.MinPrice').attr('value');

    if (MaxPrice == null || MaxPrice == undefined) {
        MaxPrice = 500000;
    }



    //$("#slider-3").slider('values', 0, minPrice);
    //$("#slider-3").slider('values', 1, MaxPrice);

    //$("#price-min").val(minPrice + " تومان");
    //$("#price-max").val(MaxPrice + " تومان");


    //$('#slider-3').slider('refresh');

    var list = readCookie('DisplayTyp_list');

    if (list == 1) {

        //var itemc = $('#Result #ProductItemsList');

        //$('#Result #ProductItemsList').remove();

        listViews();

    }
    if (grid == 1) {

        gridView();
    }

}

function onBegin() {

    $('#Result').html(

         '<div class="waiting">' +
            '<img src="/Media/loading1.gif" alt="Alternate Text" />' +

          ' </div>'
        );
    $('*').addClass('wait');

    DisableObjects();//Disable all object in begin request.
}

function DisableObjects() {

    $('.filter-box .filterItems li input[type="checkbox"]').css('pointer-events', 'none');
    $('#chkAvilable').prop("disabled", true);
    $('#SortCondition').prop("disabled", true);
    $('#SortBy').prop("disabled", true);
    $('#PageItemCount').prop("disabled", true);
    $('.closemin').css('pointer-events', 'none');
    $('#search').prop("disabled", true);
    $('#slider-3').css('pointer-events', 'none');
    $('.Paging').children().remove();
}

$('#PageItemCount').change(function () {

    var PageSize = $(this).val();

    var pages = [16, 24, 36, 48, 60];

    for (var i = 0; i <= 5; i++) {

        window.location.hash = window.location.hash.replace("/PageSize-" + pages[i], '');
    }
    AddFilter("/PageSize-" + PageSize);
})

$('#SortCondition').change(function () {

    var SortType = $(this).val();

    for (var i = 1; i <= 2; i++) {

        window.location.hash = window.location.hash.replace("/SortCondition-" + i, '');

    }
    AddFilter("/SortCondition-" + SortType);
})

$('#SortBy').change(function () {

    var SortBy = $(this).val();

    for (var i = 1; i <= 4; i++) {

        window.location.hash = window.location.hash.replace("/SortBy-" + i, '');
    }

    AddFilter("/SortBy-" + SortBy);
})

$('a.ColorMore').click(function () {

    $('#MoreColors').slideToggle();

})

$('a.CompanyMore').click(function () {

    $('#CompanyItem').slideToggle();
})

// //Compare List Visibility
var groupNameHolder, compareListNumber;

$(document).on('change', ".compare > input[type='checkbox']", function () {
    var elem = $(this);
    var id = $(this).attr('id');
    if ($(this).is(":checked")) {
        $('#compareItems').append('<img  id="image' + id + '" src="/Media/loading.gif" class="loading"/>');
        $('#compareList').slideDown("slow");
        $('.compareDown').css('display', 'none');
        if (compareListNumber <= 4) {
            $.ajax({
                url: '/Products/find',
                type: 'POST',
                datatype: 'json',
                data: "pid=" + id,
                success: function (data) {
                    if (data != null) {
                        if (groupNameHolder != 0 && groupNameHolder != data[0].categoryId) {
                            $('#image' + id).remove();
                            alert('توجه نمایید ،فقط محصولات هم گروه قابل مقایسه با یکدیگر هستند!');
                            elem.prop('checked', false);

                            return;
                        }
                        groupNameHolder = data[0].categoryId;
                        $('#image' + id).remove();
                        compareListNumber = compareListNumber + 1;
                        if (CompareItems == undefined)
                            CompareItems = '';
                        CompareItems = CompareItems + '' + 'P' + id + '/'

                        $('.compareNum').html(compareListNumber);

                        $('#compareItems').append(

                                                '<li class="col-lg-2 cmitem' + data[0].id + '" title="' + data[0].name + '" data-id="' + data[0].id + '"><span class="compareDelete" data-id="' + data[0].id + '">×</span>' +
                                                '<img src=' + data[0].thumbnileImage + '>' +
                                                '<hr>' +
                                                '<div class="compareListItemName"><span>' + data[0].name + '</span></div>' +
                                                '</li>'
                                            );

                    }
                },
                error: function (errdata, errdata1, errdata2) { $('#compareItems').html("خطا در ارسال اطلاعات به سرور" + errdata.responseText); }

            });
        }
        else {
            alert("حداکثر 5 کالا می تواند در لیست مقایسه قرار بگیرد!");
            $(this).attr('checked', false);
        }

    }
    else {
        $('.cmitem' + $(this).attr('id')).remove();
        compareListNumber = compareListNumber - 1;
        CompareItems = CompareItems.replace('P' + id + '/', '');
        $('.compareNum').html(compareListNumber);
        if (compareListNumber == 0) {
            $('#compareList').slideUp("slow");
            $('.compareDown').css('display', 'none');
            groupNameHolder = 0;
        }

    }

});

//CompareList Delete ItemscompareDelete
$(document).on('click', '#compareItems li .compareDelete', function () {
    var id = $(this).attr('data-id');
    compareListNumber = compareListNumber - 1;
    CompareItems = CompareItems.replace('P' + id + '/', '');
    $('.compareNum').html(compareListNumber);

    $('.cmitem' + id).remove();
    $('#' + id).attr('checked', false);
    if (compareListNumber == 0) {
        $('#compareList').slideUp("slow");
        $('.compareDown').css('display', 'none');
        groupNameHolder = 0;
    }

});

//Delete All Items in compare list
$("#deleteAll").click(function () {

    if (confirm("آیا برای حذف کل لیست مطمئن هستید؟")) {

        var itemLenght = $('#compareItems').children();

        for (var i = 0; i < itemLenght.length; i++) {

            var thisElement = $(itemLenght[i]);
            var id = thisElement.attr('data-id');
            $('#' + id).attr('checked', false);
        }
        $('#compareList').slideUp("slow", function () {
            $('#compareItems').empty();
            compareListNumber = 0;
            groupNameHolder = 0;
        });

    }
    else {
        return false;
    }
});

$('.compareListUper').click(function () {
    $('#compareList').slideUp(function () {
        if (compareListNumber >= 1) {
            $('.compslider').css('display', 'block');
        }
    });

})

$('.compslider').click(function () {
    $('.compslider').css('display', 'none');
    $('#compareList').slideDown('slow');

})

//Goto Compare page
$(document).on('click', '#gotCompare', function () {
    $.ajax({
        url: '/Products/Compare',
        success: function (data) {
            //this is the redirect
            document.location.href = '/Products/Compare?CompareItems=' + CompareItems + '&GroupName=' + groupNameHolder;
        }
    });

});
//CompareItems

function Compare() {

    var obj = $('#compare_items');

    $.ajax({
        url: '/Products/getGroupName',
        type: 'POST',
        datatype: 'json',
        data: "Id=" + obj.attr('data-id'),
        success: function (Result) {
            //alert()
            if (Result != null) {
                $('#GroupNameContainer').html('<a style="position:relative;top:10px;" href="/Products/Category/' + Result.aliasname + '">' + Result.fname + '</a>');
            }
        }
    });

    if (obj != undefined) {
        items = CompareItems = obj.val().replace(' ', '').split('/');
        items = items.splice(0, items.length - 1);
        for (var l = 0; l < items.length; l++) {
            items[l] = items[l].replace('P', '');
        }
        compareListNumber = items.length;

        $.ajax({
            url: '/Products/getProductList',
            type: 'POST',
            datatype: 'json',
            data: "pid=" + items,
            success: function (data) {
                copmareholder = data;
                var st = '';
                for (var i = 0; i < data.length; i++) {

                    items.push(data[i].id);

                    var price = '';

                    var NewPrice_Val = data[i].newPrice;

                    var Stock_Val = data[i].stock;

                    //امتیاز کاربران
                    var ProductScore = '<div>';

                    for (var x = 5; x >= 1; x--) {
                        if (x <= data[i].score) {
                            ProductScore = ProductScore + '<span class="starIamge-main set-main"></span>';
                        }
                        else {
                            ProductScore = ProductScore + '<span class="starIamge-main noset-main"></span>';
                        }
                    }
                    ProductScore = ProductScore + '</div>';

                    var buy = 0; design = 0; qulity = 0; tools = 0;

                    if (data[i].Buy != undefined) {
                        buy = data[i].Buy;
                    }
                    if (data[i].Design != undefined) {
                        design = data[i].Design;
                    }
                    if (data[i].Quality != undefined) {
                        qulity = data[i].Quality;
                    }
                    if (data[i].Tools != undefined) {
                        tools = data[i].Tools;
                    }

                    var Buy_Val = '<div class="compareDiv">ارزش خرید : ' + buy + '</div>';
                    var Design_Val = '<div class="compareDiv"> طراحی : ' + design + '</div>';
                    var Quality_Val = '<div class="compareDiv"> کیفیت ساخت : ' + qulity + '</div>';
                    var Tools_Val = '<div class="compareDiv"> امکانات و قابلیتها : ' + tools + '</div>';

                    //

                    if (Stock_Val != null) {
                        price = ' <div class="productComPrice">' + NewPrice_Val.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ' تومان  </div>'
                    }
                    st = st + '<td class="cmitem' + data[i].id + '" title="' + data[i].name + '" data-id="' + data[i].id + '"><div>' +
                               //'<span class="compareDelete" data-id="' + data[i].id + '">×</span>' +
                               '<img width="100" src=' + data[i].thumbnileImage + '>' +
                               '<hr>' +
                               '<div class="compareListItemName">' + data[i].name + '</div><hr></br>' +
                               //price +
                               //ProductScore +
                               //Buy_Val +
                               //Design_Val +
                               //Quality_Val +
                               //Tools_Val +
                               '</div></td>';
                }
                $('#compareTable thead tr').append(st);

                getCompareItems();

                
            },
            error: function (errdata, errdata1, errdata2) { $('#compareItems').html("خطا در ارسال اطلاعات به سرور" + errdata.responseText); }

        });
    }
};

function getCompareItems() {

    var gname = $('#compare_items').attr('data-id');

    //GetGroupSpec
    $.ajax({
        url: '/Products/getGroupSpec',
        type: 'POST',
        datatype: 'json',
        data: "groupId=" + gname,
        success: function (data) {

            var specitem = data.split(',');
            $('#pholder').append('<tr style="height:30px;"></tr>');
            var rowmode = 'odd';
            for (var m = 0; m < specitem.length; m++) {

                var tdItem = '';

                for (var j = 0; j < compareListNumber; j++) {

                    var specItem = '';
                    var holder = '';
                    var specString = '';
                    if (copmareholder[j].spec != null) {
                        specItem = copmareholder[j].spec.split(',');
                        holder = specItem[m];
                        if (holder == undefined)
                            holder = '';
                        if (specItem[m] == 'دارد')
                            holder = '<img src="/Media/public/yes.png"/>';
                        else if (specItem[m] == 'ندارد')
                            holder = '<img src="/Media/public/no.png"/>';
                        else
                            holder = specItem[m];
                    }

                    var xx = holder.split('@');
                    var style = '';
                    if (xx.length > 1) {
                        style = xx[1];
                    }

                    specString = '<span class="sp" data-id="' + copmareholder[j].id + '"><pre style="' + style + '">' + xx[0] + '</pre></span>';

                    tdItem = tdItem + '<td class="cValue ">' + specString + '</td>';



                }
                if (tdItem == '')
                    continue;
                $('#pholder').append('<tr class="' + rowmode + '"><td class="title" >' + specitem[m] + '</td>' + tdItem + '</tr>');
                if (rowmode == 'odd')
                    rowmode = 'even';
                else if (rowmode == 'even')
                    rowmode = 'odd';
            }

        }
    });
}

$(document).on('click', '.compareDelete', function () {

    $('.cmitem' + $(this).attr('data-id')).remove();

    document.location.href = document.location.href.replace('P' + $(this).attr('data-id') + '/', '');

})

$('#txtProductSearch').on('input', function () {
    //groupName = $('#compare_items').attr('data-id');

    var category = document.getElementById('Product_categoryId');

    var categoryId = category.options[category.selectedIndex].value;


    var inputedText = $(this).val();

    if (inputedText.length <= 0) {
        $('.search-result').empty();
        $('.search-result').html('موردی یافت نشد!');

        setTimeout(function () {
            $('.search-result').slideUp();

        }, 1000);

    }
    $.ajax({
        url: '/Products/getProduct',
        type: 'POST',
        datatype: 'json',
        data: "pname=" + $(this).val() + "&groupName=" + categoryId,
        success: function (data) {
            $('.search-result').empty();
            if (data.length > 0) {

                var elem = '<div class="col-lg-12 search-result"></div>';


                for (var i = 0; i < data.length; i++) {

                    $('.search-result').append(
                                                    '<div class="Searchholder" data-id="' + data[i].id + '">' +
                                                        '<div class="col-lg-3 img"><img src="' + data[i].masterImage + '" alt="Alternate Text" /></div>' +
                                                         '<div class="col-lg-9 name">' + data[i].name + '</div>' +
                                                    ' </div>'
                                                           );
                }

                $('.search-result').css('display', 'block');
            }
            else {
                $('.search-result').empty();
                $('.search-result').html('موردی یافت نشد!');

                setTimeout(function () {
                    $('.search-result').slideUp();

                }, 1000);
            }
        },
        error: function (errdata, errdata1, errdata2) { $('#compareItems').html("خطا در ارسال اطلاعات به سرور" + errdata.responseText); }

    });


})

var copmareholder = null;
var compareListNumber = 0;
var items;

$('#gridbtn').click(function () {

    eraseCookie('list');
    createCookie('grid', 1, 30);

    gridView();
})

function gridView() {

    $('.cover').removeClass('fit');

    $('.product-items-continare').removeClass('fullwidth');

    $('.ExtraInfo').css('display', 'none');

    $('.productTilte').css('display', 'block');

}

$('#listbtn').click(function () {

    eraseCookie('grid');
    createCookie('list', 1, 30);

    listViews();

})

function listViews() {

    //alert('list');

    $(' #ProductItemsList .product-items-continare').css('width', '100% !important');

    $('.product-items-continare').addClass('fullwidth');

    $('.ExtraInfo').css('display', 'block');

    $('.productTilte').css('display', 'none');

    $('.product-items-continare').addClass('tright');

    $('.productColor').removeClass('tcenter');

    $('.productColor').css('padding-right', '50px');

    $('.productStar').removeClass('tleft');

    $('.productStar').css('padding-right', '40px');

    $('.productoldPrice').css('top', '20px');

    $('.productoldPrice').css('position', 'relative');

    $('.compare').css('padding-right', '30px');

    $('.cover').addClass('fit');
}

$(document).ready(function () {

    $('.product-items-continare').addClass('fullwidth');
    $('.product-items-continare.pSearch').removeClass('fullwidth');
    var listbtn = readCookie('list');
    var gridbtn = readCookie('grid');

})

function createCookie(name, value, days) {
    var expires;

    if (days) {
        var date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        expires = "; expires=" + date.toGMTString();
    } else {
        expires = "";
    }
    document.cookie = encodeURIComponent('DisplayTyp_' + name) + "=" + encodeURIComponent(value) + expires + "; path=/";
}

function readCookie(name) {
    var nameEQ = encodeURIComponent(name) + "=";
    var ca = document.cookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) === ' ') c = c.substring(1, c.length);
        if (c.indexOf(nameEQ) === 0) return decodeURIComponent(c.substring(nameEQ.length, c.length));
    }
    return null;
}

function eraseCookie(name) {
    createCookie(name, "", -1);
}

$(document).on('click', '.closemin', function () {

    var Id = $(this).attr('data-id');


    $('.' + Id + ' input[type="checkbox"]').prop('checked', false);

    $(this).parent().remove();

    RemoveFilter('/' + Id);

    if (Id == 'Status-1') {

        $('#chkAvilable').prop('checked', false);
    }
})

function xf() {

    var list = readCookie('DisplayTyp_list');

    var grid = readCookie('DisplayTyp_grid');

    var selectedCategoryId = $('#SelectedCategory').attr('data-id');

    var selectedCategoryName = $('#SelectedCategory').attr('name');

    // $('.filters').append('<li id="Category-' + selectedCategoryId + '"><span>' + selectedCategoryName + '</span><span class="closemin" data-id="Category-' + selectedCategoryId + '">×</span></li>');

    //AddFilter("/Category-" + selectedCategoryId);

    getSelectedGroupItems();

    //if (list == 1) {

    //    var itemc = $('#Result #ProductItemsList');

    //    $('#Result #ProductItemsList').remove();



    //}

    var url = document.location.href.split('#');

    if (url.length > 1) {

        var urlFilters = url[1].split('/');

        for (var i = 0; i < urlFilters.length; i++) {

            if (urlFilters[i] != "") {

                var SearchItem = urlFilters[i].split('-');
                var SearchString = SearchItem[0];
                var SearchId = SearchItem[1];

                /*****************************************************************/

                //Category
                if (SearchString == 'Category') {
                    var elem = $('.' + urlFilters[i] + ' input[type="checkbox"]');

                    elem.prop('checked', true);

                    var Name = elem.attr('name');
                    if (Name != undefined)
                        $('.filters').append('<li id="Category-' + SearchId + '"><span>' + Name + '</span><span class="closemin" data-id="Category-' + SearchId + '">×</span></li>');
                }

                //Company
                if (SearchString == 'Company') {

                    var elem = $('.' + urlFilters[i] + ' input[type="checkbox"]');

                    elem.prop('checked', true);

                    var Name = elem.attr('name');
                    if (Name != undefined)
                        $('.filters').append('<li id="Company-' + SearchId + '"><span>' + Name + '</span><span class="closemin" data-id="Company-' + SearchId + '">×</span></li>');

                }

                //Color
                if (SearchString == 'Color') {

                    var elem = $('.' + urlFilters[i] + ' input[type="checkbox"]');

                    elem.prop('checked', true);

                    var Name = elem.attr('name');
                    if (Name != undefined)
                        $('.filters').append('<li id="Color-' + SearchId + '"><span>' + Name + '</span><span class="closemin" data-id="Color-' + SearchId + '">×</span></li>');

                }

                //Status
                if (SearchString == 'Status') {

                    $('#chkAvilable').prop('checked', true);

                    $('.filters').append('  <li id="Status-1"><span>موجود</span><span class="closemin" data-id="Status-1">×</span></li>');


                }

                //PageSize
                if (SearchString == 'PageSize') {

                    if (SearchId == 16) {
                        $('#PageItemCount').prop("selectedIndex", 0);
                    }
                    if (SearchId == 24) {
                        $('#PageItemCount').prop("selectedIndex", 1);
                    }
                    if (SearchId == 36) {
                        $('#PageItemCount').prop("selectedIndex", 2);
                    }
                    if (SearchId == 48) {
                        $('#PageItemCount').prop("selectedIndex", 3);
                    }
                    if (SearchId == 60) {
                        $('#PageItemCount').prop("selectedIndex", 4);
                    }
                }

                //SortCondition
                if (SearchString == 'SortCondition') {
                    if (SearchId == 1) {
                        $('#SortCondition').prop("selectedIndex", 0);
                    }
                    if (SearchId == 2) {
                        $('#SortCondition').prop("selectedIndex", 1);
                    }
                }

                //SortBy
                if (SearchString == 'SortBy') {
                    if (SearchId == 1) {
                        $('#SortBy').prop("selectedIndex", 0);
                    }
                    if (SearchId == 2) {
                        $('#SortBy').prop("selectedIndex", 1);
                    }
                    if (SearchId == 3) {
                        $('#SortBy').prop("selectedIndex", 2);
                    }
                    if (SearchId == 4) {
                        $('#SortBy').prop("selectedIndex", 3);
                    }
                }

                ////PageNumber
                //if (SearchString == 'PageNo') {

                //    $('.pageItem').removeClass('current');

                //    $('#page-' + SearchId).addClass('current');
                //}
            }

        }
    }

    slider();


    $('.RootItem-child').slideDown();

}

function getSelectedGroupItems() {

    var items = $('#filterByCategory').children('li').children('.selectedCat');

    var filterItems = '';

    for (var i = 0; i < items.length; i++) {

        var fitem = items[i];

        filterItems = filterItems + "/Category-" + $(fitem).attr('data-id');

    }

    var result = '/PageNo-1' + '/PageSize-16';


    var url = document.location.href.split('#');

    if (url.length > 1) {

        window.location.hash = window.location.hash.replace(url[1], '');
    }
    AddFilter(result);
}

function slider() {

    $("#slider-3").slider({
        range: true,
        min: 0,
        max: 2000000,
        step: 2000000 / 20,
        values: [0, 2000000],
        slide: function (event, ui) {

            $("#price-min").val(ui.values[0] + " تومان");
            $("#price-max").val(ui.values[1] + " تومان");

        },
        stop: function (event, ui) {

            minPrice = ui.values[0];
            maxValue = ui.values[1];

            var url = document.location.href.split('#');

            if (url.length > 1) {
                var urlFilters = url[1].split('/');

                for (var i = 0; i < urlFilters.length; i++) {

                    if (urlFilters[i] != "") {

                        var SearchItem = urlFilters[i].split('-');
                        var SearchString = SearchItem[0];

                        if (SearchString == 'MaxPrice' || SearchString == 'MinPrice') {

                            window.location.hash = window.location.hash.replace('/' + urlFilters[i], '');
                        }
                    }
                }
            }

            AddFilter("/MinPrice-" + ui.values[0] + "/MaxPrice-" + ui.values[1]);

            $("#price-min").val(ui.values[0] + " تومان");
            $("#price-max").val(ui.values[1] + " تومان");

        }

    });
    $("#price-min").val(0 + " تومان");
    $("#price-max").val(2000000 + " تومان");
}

$(document).on('click', '.pageItem', function (event) {



    var elem = $('.pageItem.current');

    window.location.hash = window.location.hash.replace('/' + $(elem).attr('data-page'), '');

    $('#SearcheUrl').val(window.location.href);

    var pageId = $(this).attr('data-id');



    var pageNumber = $(this).attr('data-page');

    $('.pageItem').removeClass('current');

    $(this).addClass('current');

    AddFilter('/' + pageNumber);

    if (pageId > 1) {

        var Item = document.getElementById('PrevPage');
        $('#PrevPage').remove();
    }

    $('html, body').animate({
        scrollTop: $(".ListHeader").offset().top
    }, 1000, "easeInOutCirc");
    return false;
    
})

$(document).on('click', '.PrevPage', function () {

    var CurrentPage = $('.pageItem.current');

    alert(CurrentPage.attr('data-id'));
})

$(document).on('mouseover', '.product-items-continare', function () {

    //$('.product-items-continare').not($(this)).addClass('hoverd');

})

$(document).on('mouseleave', '.product-items-continare', function () {

    //$('*').removeClass('hoverd');

})

$(document).on('click', '.product-link', function () {
    $.ajax({
        url: '/Products/visited',
        type: 'post',
        data: { pid: $(this).attr('data-id') }
    })
})
