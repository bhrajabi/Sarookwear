var _gridListUrl;
var _dataId;
var _PopupId;
var _PopupStringValue;
var _FileManagerSelectedPath;
var _FileManagerSelectorId;
var OnlineUsersCount;
var inp;
var date_selector_Id;
var date_selector_ModalId;
var date_selector_ModalId_input;
var date_selector_ModalId_delete;
document.onkeyup = function (e) {
    if (e.which == 115) {
        ShowFileManager();
    }
    if (e.which == 118) {
        ShowOnline();
    }
};

$(document).on("change", "#LanguageId", function () {
    $("#frm-filter").submit();
})

$("#btnExport").click(function () {
    $("#tblExport").btechco_excelexport({
        containerid: "tblExport"
       , datatype: $datatype.Table
    });
});

//$(window).resize(function(){
//    $('span').text(x += 1);
//});

function Localize() {
    var map_format_arabic = ["&\#1776;", "&\#1777;", "&\#1778;", "&\#1779;", "&\#1780;", "&\#1781;", "&\#1782;", "&\#1783;", "&\#1784;", "&\#1785;"];

    $.each($('.per'), function () {
        var n = $(this).text().replace(/\d(?=[^<>]*(<|$))/g, function ($0) { return map_format_arabic[$0] });
        $(this).html(n);
    });
}

function digitformat(input) {

    var nStr = input.value + '';
    nStr = nStr.replace(/\,/g, "");
    x = nStr.split('.');
    x1 = x[0];
    x2 = x.length > 1 ? '.' + x[1] : '';
    var rgx = /(\d+)(\d{3})/;
    while (rgx.test(x1)) {
        x1 = x1.replace(rgx, '$1' + ',' + '$2');
    }
    input.value = x1 + x2;
}

function Touch() {
    $(".number").TouchSpin({
        min: 0,
        max: 10000000,
        decimals: 0,
        forcestepdivisibility: "none",
        verticalbuttons: true,
    });
    $(".day").TouchSpin({
        min: 1,
        max: 30,
        decimals: 0,
        forcestepdivisibility: "none",
        verticalbuttons: true,
        postfix: "روز"
    });
    $(".price").TouchSpin({
        min: 0,
        max: 100000000,
        decimals: 0,
        forcestepdivisibility: "none",
        verticalbuttons: true,
        postfix: "تومان"
    });
    $(".percent").TouchSpin({
        min: 0,
        max: 100,
        decimals: 0,
        forcestepdivisibility: "none",
        verticalbuttons: true,
        postfix: "%"
    });
}



$(function () {

    //if ($.connection != undefined) {
    //    var userActivity = $.connection.userActivityHub;
    //    userActivity.client.updateUsersOnlineCount = function (count) {
    //        OnlineUsersCount = count;
    //    };
    //    $.connection.hub.start();
    //}

    $('.sidebar').css('display', 'none');
    $('.sidebar').css('z-index', '-1');
    $('#page-wrapper').css('margin', '0');


    $('#wrapper').fadeIn(100);

    var x = $('#page-container').position();

    if (x != undefined) {
        $('#page-container').css('height', 'calc(100vh - 65px)');
        SetOrderableFiled();

    }
    var _x = $('.page-box').position();
    if (_x != undefined) {
        //  $('.page-box').css('min-height', 'calc(100vh - 132px)');
    }


    $('.sidebar-nav').css('height', 'calc(100vh - 65px)');

    //$('.t-body').css('height', 'calc(100vh)');

    Touch();

    $(".tags").keypress(function (event) {
        if (event.keyCode == 13) {
            event.preventDefault();
        }
    }).tagsinput();

    $(".tabs").tabs();

    $(".date").date();

    $(".editor").ckeditor();

    $(".keys").keypress(function (event) {
        if (event.keyCode == 13) {
            event.preventDefault();
        }
    }).tagsinput();

    Localize();

    $('.loading-container').append('<div class="cover" style="display:none"><div><img src="/Content/Images/public/loading.gif" width="40" /> <span>در حال بارگذاری...</span></div></div>');
    $('.input-container').append('<a href="javascript:;" class="delete-item">×</a>');
    $('.date-container').append('<a href="javascript:;" class="delete-item">×</a>');
    $('.date-container').append('<a href="javascript:;" class="show-date" ><i class="fal fa-calendar"></i></a>');

})



$(document).on('click', '#show-side', function () {

    var check = $(this).attr('data-check');

    if (check == "1") {
        $('.sidebar').css('display', 'block');
        $('.sidebar').css('z-index', '1');
        $('#page-wrapper').css('margin', '0 250px 0 0');
        $(this).attr('data-check', "0");
    }
    else {
        $('.sidebar').css('display', 'none');
        $('.sidebar').css('z-index', '-1');
        $('#page-wrapper').css('margin', '0');
        $(this).attr('data-check', "1");
    }

})

/***********date*************/
$.fn.date = function () {

    $(this).pDatepicker({
        initialValue: true,
        format: 'YYYY/MM/DD',
        text: 'en',
        autoClose: true,
        local: 'en'
    });
}

$('form').on('focus', 'input[type="text"].date', function () {
    inp = $(this);
    date_selector_Id = $(this).attr('data-id');
});

$(document.body).on('click', '[data-unix]', function () {

    setTimeout(function () {
        var y, m, d;
        var pdate = inp.val();

        y = pdate.substr(0, 4).toEnDigit();
        m = pdate.substr(5, 2).toEnDigit();
        d = pdate.substr(8, 2).toEnDigit();

        var g = JalaliDate.jalaliToGregorian(y, m, d);

        $('#' + date_selector_Id).val(g);

    }, 200)
});

String.prototype.toEnDigit = function () {
    return this.replace(/[\u06F0-\u06F9]+/g, function (digit) {
        var ret = '';
        for (var i = 0, len = digit.length; i < len; i++) {
            ret += String.fromCharCode(digit.charCodeAt(i) - 1728);
        }

        return ret;
    });
};

function setDate(a, f) {

    //چک کردن روز
    var d = document.getElementById("Day_" + a);
    day = d.options[d.selectedIndex].value;
    //ماه
    var m = document.getElementById("Month_" + a);
    month = m.options[m.selectedIndex].value;
    //سال
    var y = document.getElementById("Year_" + a);
    year = y.options[y.selectedIndex].value;

    if (day >= 1 && month >= 1 && year >= 1) {
        if (day.length <= 1) {
            day = '0' + day;
        }
        if (month.length <= 1) {
            month = '0' + month;
        }

        document.getElementById(a).value = f == true ? year + "/" + month + "/" + day : JalaliDate.jalaliToGregorian(year, month, day);

    }
}

function ShowFileManager(id) {

    _FileManagerSelectorId = id;

    $('#main-body #wrapper').append(
                    '<div id="popup-filemanager" class="dialog" title="" style="display:none;">' +
                    '<iframe src="/P/FileManager" data-id="' + id + '" frameborder="0" style="overflow:hidden;height:100%;width:100%" height="100%" width="100%"></iframe>' +
                    '</div>'
                    );

    var width = window.innerWidth;
    var height = window.innerHeight;

    $('#popup-filemanager').dialog({
        modal: true,
        height: height / 2 + 200,
        width: width / 2 + 200,
    });
    $(".ui-dialog-title").attr('title', 'مدیریت فایل');
    $('.ui-dialog-titlebar-close').html('×');
    $('.ui-dialog-title').html('مدیریت فایل');
}

function ShowOnline() {

    $('#main-body #wrapper').append(
                    '<div id="popup-filemanager" class="dialog" title="" style="display:none;padding:15px">' +
                    '<iframe src="/OnlineDevice?Layout=SinglePage" frameborder="0" style="overflow:hidden;height:100%;width:100%" height="100%" width="100%"></iframe>' +
                    '</div>'
                    );

    var width = window.innerWidth;
    var height = window.innerHeight;

    $('#popup-filemanager').dialog({
        modal: true,
        height: height / 2 + 200,
        width: width / 2 + 200,
    });
    $(".ui-dialog-title").attr('title', 'مانیتورینگ آنلاین');
    $('.ui-dialog-titlebar-close').html('×');
    $('.ui-dialog-title').html('مانیتورینگ آنلاین');
}

$(document).on('click', '.show-date', function () {
    var selectMonth, selectYear;
    var elemInput = $(this).parent().find('input.show-date');
    date_selector_ModalId_delete = $(this).parent().find('.delete-item');
    var elem =
       '<div id="BDateModal" style="display:none;">' +
            '<div class="modal-header">' +
                    '<div class="row top-selector">' +

                   '</div>' +
            '</div>' +
           '<div class="modal-body">' +

           '</div>' +
   '</div>';
    $('body').append(elem);

    date_selector_ModalId = elemInput;
    date_selector_ModalId_input = $(elemInput).attr('data-field-miladi');

    $('#BDateModal').dialog({ modal: true, width: 370 });
    $('.ui-dialog-titlebar-close').html('×');
    $('.ui-dialog-title').html("تقویم شمسی");

    $.ajax({
        url: '/BPersianDate/BDate/TopDate',
        type: 'post',
        success: function (result) {
            selectMonth = result.month;
            selectYear = result.year;
            $('.top-selector').html(
                '<div class="col-xs-7 B_month_select">' + selectMonth + '</div>' +
                '<div class="col-xs-5 B_year_select">' + selectYear + '</div>');
            LoadDate();

            
        }
    })
})

function LoadDate() {
    $.ajax({
        url: '/BPersianDate/BDate/Date',
        type: 'post',
        data: { year: $('#BYear').val(), month: $('#BMonth').val(), date: $('#' + date_selector_ModalId_input).val() },
        success: function (result) {
            $('.modal-body').html(result.days);
            //Localize();
        }
    })
}

$(document.body).on('dblclick', '.B_days td a', function () {
    $(date_selector_ModalId).val($(this).attr('data-shamsi'));
    $('#' + date_selector_ModalId_input).val($(this).attr('data-miladi'));
    if ($('#' + date_selector_ModalId_input).val() != null || $('#' + date_selector_ModalId_input).val() != '') {
        $('#' + date_selector_ModalId_input).parent().find('.date-clear').css('display', 'block');
    }
    else {
        $('#' + date_selector_ModalId_input).parent().find('.date-clear').css('display', 'none');
    }
    $("#BDateModal").dialog("close");

    if ($(date_selector_ModalId).val().length > 0) {
        $(date_selector_ModalId_delete).show();
    }
    else {
        $(date_selector_ModalId_delete).hide();
    }

})

$(document.body).on('click', '.date-clear', function () {
    $(this).parent().find('span').empty();
    $('#' + $(this).attr('data-filed')).val('');
    $(this).css('display', 'none');
})

function msg(type, text) {
    ssi_modal.notify(type, {
        position: 'right bottom',
        content: text,
        title: 'توجه'
    })
}

/******************************************/

$(document).on('click', '.view-timezoneInfo', function () {

    $('body').append('<div id="TimeZoneInfo"></div>');
    $.ajax({
        url: '/TZ/TimeZoneInfo',
        type: 'post',
        data: { id: $(this).attr('data-id') },
        success: function (result) {
            $('#TimeZoneInfo').html(result);
            $('#TimeZoneInfo').dialog({ modal: true, width: 900 });
            $('.ui-dialog-titlebar-close').html('×');
            $('.ui-dialog-title').html("اطلاعات آئین نامه");
        }
    });
})

$(document).on('click', '.check-connection', function () {
    $.ajax({
        url: '/Devices/CheckConnection',
        type: 'post',
        data: { Id: $(this).attr('data-id') },
        beforeSend: function () {
            $(document).find('#loading').fadeIn();
        },
        success: function (result) {
            $(document).find('#loading').fadeOut();
            eval(result.Script);
        }
    });
})

$(document).on('click', '.restart-device', function () {
    $.ajax({
        url: '/Devices/Restart',
        type: 'post',
        data: { Id: $(this).attr('data-id') },
        beforeSend: function () {
            $(document).find('#loading').fadeIn();
        },
        success: function (result) {
            $(document).find('#loading').fadeOut();
            eval(result.Script);
        }
    });
})

$(document).on('click', '.acUnlock', function () {
    $.ajax({
        url: '/Devices/acUnlock',
        type: 'post',
        data: { Id: $(this).attr('data-id') },
        beforeSend: function () {
            $(document).find('#loading').fadeIn();
        },
        success: function (result) {
            $(document).find('#loading').fadeOut();
            eval(result.Script);
        }
    });
})

$(document).on('click', '.input-container a.delete-item', function () {
    $(this).parent().find('input').attr('value', '');
    $(this).hide();
})

$(document).on('focus', '.input-container input', function () {
    if ($(this).val().length > 0) {
        $(this).parent().find('a.delete-item').show();
    }
    else {
        $(this).parent().find('a.delete-item').hide();
    }
});

$(document).on('click', '.date-container a.delete-item', function () {
    $(this).parent().find('input').val('');
    $(this).parent().find('input').attr('value', '');
    $(this).hide();
})

$(document).on('focus', '.date-container input.show-date', function () {
    if ($(this).val().length > 0) {
        $(this).parent().find('a.delete-item').show();
    }
    else {
        $(this).parent().find('a.delete-item').hide();
    }
});

/**********************/
var x_Holder_Container;

function x_holder() {
    x_Holder_Container = $('.x-holder');

    jQuery.each($('.x-holder'), function (i, val) {
        console.log(i);
    });

}

$(document).on('focus', '.x-holder > input.x-input', function (event) {
    LoadDropdown($(this).val());
});

var interval = 0;

$(document).on('input', '.x-holder input.x-input', function (event) {
    LoadDropdown($(this).val());
});

function LoadDropdown(a) {
    $('.x-holder').append('<img id="_Loading" src="/Content/Images/loading.gif" />');
    clearTimeout(interval);
    interval = setTimeout(function () {
        var value = $('.x-holder input.x-input').val();

        $.ajax({
            url: $('.x-holder input.x-input').attr('data-url'),
            type: 'post',
            data: { txt: value },

            success: function (result) {
                $('.dropdown-list-holder').empty();
                for (var i = 0; i < result.length; i++) {
                    $('.dropdown-list-holder').append('<li data-id="' + result[i].Id + '"><a>' + result[i].Title + '</a></li>');
                }
                if (result.length > 0)
                    $('.dropdown-list-holder').slideDown();
                else
                    $('.dropdown-list-holder').append('<li>موردی یافت نشد</li>');
                $('.x-holder').find('img').remove();
            }
        });

    }, 500);
}

$(document).on('click', '.dropdown-list-holder li a', function () {

    var value = $(this).parent().attr('data-id');

    var id = 'item-' + $('.x-item-holder').children().length;


    var finded = x_list_holder.filter(function (x) {
        return x === value
    })[0];


    if (/*x_list_holder.find(c=>c === value)*/ finded == undefined) {
        $('.x-item-holder').append('<li><span id="value-' + id + '">' + $(this).text() + '</span><a data-value="' + value + '" href="#" id="' + id + '"> × </a></li>');
        x_list_holder.push(value);

        if (x_list_holder[0] == "") {
            x_list_holder.splice(0, 1);
        }

        $(this).parents('.x-holder').find('.x-holder-value').val(x_list_holder);
    }

    ///Get Consumer Units
    $.ajax({
        url: '/Companies/ConsumerUnits',
        type: 'post',
        data: { id: value },
        success: function (result) {
            for (var i = 0; i < result.length; i++) {
                $('#dep').append('<li><input type="checkbox" name="units" value=' + result[i].Id + '> <span>' + result[i].Title + '<span> </li>');
            }
        }
    });



    $('.dropdown-list-holder').css('display', 'none');



})

var x_list_holder = [];
$(document).on('click', '.x-item-holder a', function () {
    $(this).parent().find('#value-' + $(this).attr('id'));
    var itemtoRemove = $(this).attr('data-value');
    x_list_holder.splice($.inArray(itemtoRemove, x_list_holder), 1);
    console.log(x_list_holder);
    if (x_list_holder[0] == "") {
        x_list_holder.splice(0, 1);
    }
    $(this).parents('.x-holder').find('.x-holder-value').val(x_list_holder);
    $(this).parent().remove();
});

$(document).mouseup(function (e) {
    var searchWrapper = $('.x-holder');
    // if the target of the click isn't the container nor a descendant of the container
    if (!searchWrapper.is(e.target) && searchWrapper.has(e.target).length === 0) {
        $('.dropdown-list-holder').slideUp();
    }
});

+function (a) { "use strict"; function b(b) { return this.each(function () { var d = a(this), e = d.data("bs.toggle"), f = "object" == typeof b && b; e || d.data("bs.toggle", e = new c(this, f)), "string" == typeof b && e[b] && e[b]() }) } var c = function (b, c) { this.$element = a(b), this.options = a.extend({}, this.defaults(), c), this.render() }; c.VERSION = "2.2.0", c.DEFAULTS = { on: "", off: "", onstyle: "primary", offstyle: "default", size: "normal", style: "", width: null, height: null }, c.prototype.defaults = function () { return { on: this.$element.attr("data-on") || c.DEFAULTS.on, off: this.$element.attr("data-off") || c.DEFAULTS.off, onstyle: this.$element.attr("data-onstyle") || c.DEFAULTS.onstyle, offstyle: this.$element.attr("data-offstyle") || c.DEFAULTS.offstyle, size: this.$element.attr("data-size") || c.DEFAULTS.size, style: this.$element.attr("data-style") || c.DEFAULTS.style, width: this.$element.attr("data-width") || c.DEFAULTS.width, height: this.$element.attr("data-height") || c.DEFAULTS.height } }, c.prototype.render = function () { this._onstyle = "btn-" + this.options.onstyle, this._offstyle = "btn-" + this.options.offstyle; var b = "large" === this.options.size ? "btn-lg" : "small" === this.options.size ? "btn-sm" : "mini" === this.options.size ? "btn-xs" : "", c = a('<label class="btn">').html(this.options.on).addClass(this._onstyle + " " + b), d = a('<label class="btn">').html(this.options.off).addClass(this._offstyle + " " + b + " active"), e = a('<span class="toggle-handle btn btn-default">').addClass(b), f = a('<div class="toggle-group">').append(c, d, e), g = a('<div class="toggle btn" data-toggle="toggle">').addClass(this.$element.prop("checked") ? this._onstyle : this._offstyle + " off").addClass(b).addClass(this.options.style); this.$element.wrap(g), a.extend(this, { $toggle: this.$element.parent(), $toggleOn: c, $toggleOff: d, $toggleGroup: f }), this.$toggle.append(f); var h = this.options.width || Math.max(c.outerWidth(), d.outerWidth()) + e.outerWidth() / 2, i = this.options.height || Math.max(c.outerHeight(), d.outerHeight()); c.addClass("toggle-on"), d.addClass("toggle-off"), this.$toggle.css({ width: h, height: i }), this.options.height && (c.css("line-height", c.height() + "px"), d.css("line-height", d.height() + "px")), this.update(!0), this.trigger(!0) }, c.prototype.toggle = function () { this.$element.prop("checked") ? this.off() : this.on() }, c.prototype.on = function (a) { return this.$element.prop("disabled") ? !1 : (this.$toggle.removeClass(this._offstyle + " off").addClass(this._onstyle), this.$element.prop("checked", !0), void (a || this.trigger())) }, c.prototype.off = function (a) { return this.$element.prop("disabled") ? !1 : (this.$toggle.removeClass(this._onstyle).addClass(this._offstyle + " off"), this.$element.prop("checked", !1), void (a || this.trigger())) }, c.prototype.enable = function () { this.$toggle.removeAttr("disabled"), this.$element.prop("disabled", !1) }, c.prototype.disable = function () { this.$toggle.attr("disabled", "disabled"), this.$element.prop("disabled", !0) }, c.prototype.update = function (a) { this.$element.prop("disabled") ? this.disable() : this.enable(), this.$element.prop("checked") ? this.on(a) : this.off(a) }, c.prototype.trigger = function (b) { this.$element.off("change.bs.toggle"), b || this.$element.change(), this.$element.on("change.bs.toggle", a.proxy(function () { this.update() }, this)) }, c.prototype.destroy = function () { this.$element.off("change.bs.toggle"), this.$toggleGroup.remove(), this.$element.removeData("bs.toggle"), this.$element.unwrap() }; var d = a.fn.bootstrapToggle; a.fn.bootstrapToggle = b, a.fn.bootstrapToggle.Constructor = c, a.fn.toggle.noConflict = function () { return a.fn.bootstrapToggle = d, this }, a(function () { a("input[type=checkbox][data-toggle^=toggle]").bootstrapToggle() }), a(document).on("click.bs.toggle", "div[data-toggle^=toggle]", function (b) { var c = a(this).find("input[type=checkbox]"); c.bootstrapToggle("toggle"), b.preventDefault() }) }(jQuery);
//# sourceMappingURL=bootstrap-toggle.min.js.map