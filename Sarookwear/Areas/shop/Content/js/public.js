var productImageWrapper;
function lightSlider(d, a, i) {
    var slider = $(d).lightSlider({
        item: i,
        auto: a,
        easing: 'cubic-bezier(0.25, 0, 0.25, 1)',
        speed: 600,
        pager: false,
    });

}

function lightSliderOne(d, a, i) {
    productImageWrapper = $(d).lightSlider({
        item: i,
        auto: a,
        easing: 'cubic-bezier(0.25, 0, 0.25, 1)',
        speed: 600,
        pager: true,
        controls: true,
        rtl: true,
        adaptiveHeigth: true,
        onAfterSlide: (x, idx) => {
            $(document).find('.color-option option')[idx].selected = true;
        }
    });
}

function loadAnimations() {
    var elements = document.getElementsByClassName('sar');
    for (var i = 0; i < elements.length; i++) {
        elements[i].style.animationDelay = elements[i].getAttribute('sar-delay');
        elements[i].classList.add('animated');
    }
}
$(function () {
    //InitialSlider();
    $('body').fadeIn(1000);
    loadAnimations();

    //$.ajax({
    //    url: '/shop/main/Popup',
    //    type: 'post',
    //    success: function (r) {
    //        if (r.success) {

    //            var popupState = getCookie("popup");

    //            if (popupState != 'shown') {
    //                var w = $(window).width() / 2;
    //                var h = 500;

    //                let data = [{
    //                    title: 'اطلاعیه',
    //                    html: r.html,
    //                    width: w,
    //                    height: h,
    //                    overflowY: 'hidden'
    //                }];
    //                PopupChat(data);

    //                $("#popup").delay(2000).fadeIn();
    //                //localStorage.setItem('popState', 'shown')

    //                setCookie("popup", "shown", 5);

    //            }
    //        }
    //        else {
    //            //localStorage.clear();
    //        }

    //    }
    //});

    $('.tabs li a').tabs();
    Localize();


    $('.date-container').append('<a href="javascript:;" class="delete-item">×</a>');
    $('.date-container').append('<a href="javascript:;" class="show-date" ><i class="fa fa-calendar"></i></a>');
})

$(document).on('click', '.show-date', function () {
    var selectMonth, selectYear;
    var elemInput = $(this).parent().find('input.show-date');
    date_selector_ModalId_delete = $(this).parent().find('.delete-item');

    date_selector_ModalId = elemInput;
    date_selector_ModalId_input = $(elemInput).attr('data-field-miladi');

    $.ajax({
        url: '/BPersianDate/BDate/TopDate',
        type: 'post',
        beforeSend: function () {
            toastr.info('لطفاً چند لحظه منتظر بمانید', 'در حال درخواست');
        },
        success: function (result) {
            toastr.remove();
            selectMonth = result.month;
            selectYear = result.year;
            $('.date-header').html(
                '<div class="col-xs-7 B_month_select">' + selectMonth + '</div>' +
                '<div class="col-xs-5 B_year_select">' + selectYear + '</div>');
            LoadDate();

            $('#DateModal').modal();
        }
    })
})

function LoadDate() {
    $.ajax({
        url: '/BPersianDate/BDate/Date',
        type: 'post',
        data: { year: $('#BYear').val(), month: $('#BMonth').val(), date: $('#' + date_selector_ModalId_input).val() },
        success: function (result) {
            $('.date-body').html(result.days);
            Localize();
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
    $('#DateModal').modal('hide');

    if ($(date_selector_ModalId).val().length > 0) {
        $(date_selector_ModalId_delete).show();
    }
    else {
        $(date_selector_ModalId_delete).hide();
    }

})

$(document.body).on('click', '.delete-item', function () {
    $(this).parent().find('input').val('');
    $(this).css('display', 'none');
})


function InitialSlider() {
    //slider('.slides', false);
}

function Localize() {
    var map_format_arabic = ["&\#1776;", "&\#1777;", "&\#1778;", "&\#1779;", "&\#1780;", "&\#1781;", "&\#1782;", "&\#1783;", "&\#1784;", "&\#1785;"];

    $.each($('.per'), function () {
        var n = $(this).text().replace(/\d(?=[^<>]*(<|$))/g, function ($0) { return map_format_arabic[$0] });
        $(this).html(n);
    });
}

function digitformat(a) {
    var nStr = a + '';
    nStr = nStr.replace(/\,/g, "");
    x = nStr.split('.');
    x1 = x[0];
    x2 = x.length > 1 ? '.' + x[1] : '';
    var rgx = /(\d+)(\d{3})/;
    while (rgx.test(x1)) {
        x1 = x1.replace(rgx, '$1' + ',' + '$2');
    }
    return x1 + x2;
}

$('.tree-view').find('button').click((e) => {
    const btn = $(e.currentTarget);
    btn.siblings('ul').slideToggle();
    btn.toggleClass('expanded');
});

function ShowPopup(width, height, title, html) {

    var header = '<div class="popup-header"><span>' + title + '</span> <a href="javascript:;" class="close-popup"></a></div>';

    var elem = '<div class="popup" style="width:' + width + 'px;height:' + height + 'px">' + header + '<div id="popup-content"></div></div>';

    $('body').append('<div class="popup-view">' + elem + '</div>');

    $($(html)[0]).addClass('show');

    $('body').find('#popup-content').html($(html)[0]);
}

$(document).on('click', '.close-popup', function () {
    $('body').find('.popup-view').remove();
})


$.fn.tabs = function () {
    this.each(function () {
        if ($(this).is('a')) {
            $(this).click(function (e) {
                e.preventDefault();
                $('.tab-item').hide();
                $('.tabs li').removeClass("active");
                $($('#' + $(this).attr('data-id'))).fadeIn(300);
                $(this).parent().addClass("active");

            });
        }
    });
};

//Cart

$(document).on('click', '.AddToCart', function (e) {
    e.preventDefault();

    var ProductId = $(this).attr('data-id');
    // var attrId = $('input.attr-item:checked', '#attr-form').val();
    var varId = $('#selected-varaible').val();
    if (!varId) {
        toastr.warning('اندازه و رنگ را انتخاب نمایید');
        return
    }

    $.ajax({
        url: '/shop/cart/AddToCart',
        data: { Id: ProductId, Count: 1, varId: $('#selected-varaible').val() },
        type: 'POST',
        datatype: 'JSON',
        success: function (result) {
            eval(result.Script);
            if (result.Success) {
                var cartNumber = $(document).find('#cartNo');
                if (!cartNumber) cartNumber = window.parent.document.find('#cartNo')
                cartNumber.html(result.Count);
                //document.location = '/shop/cart';
                Localize();
            }
        },
        error: function () {
            alert("خطایی رخ داده است");
        }

    })

})

$(document).on('click', '.deleteProduct', function () {

    var ProductId = $(this).attr('data-id');
    var varId = $(this).attr('data-attr');
    var elem = $('#item' + varId);
    $.ajax({
        url: '/shop/Cart/RemoveCart',
        data: { Id: ProductId, varId: varId },
        type: 'POST',
        datatype: 'json',
        success: function (result) {
            if (result != null) {
                elem.remove();
                $('#cartNo').html(result.Html);
                location.reload();
                eval(result.Script);
            }
        },
        error: function () {
            alert("خطایی رخ داده است");
        }

    })
})

$(document).on('change', '.UpdateCart', function (e) {
    e.preventDefault();

    var productId = $(this).attr('data-id');
    var varId = $(this).attr('data-attr');

    UpdateCart(productId, $(this).val(), varId)

})


function UpdateCart(productId, count, varId, url) {
    $.ajax({
        url: '/shop/cart/UpdateCart',
        data: { Id: productId, Count: count, varId: varId },
        type: 'POST',
        datatype: 'JSON',
        success: function (result) {
            eval(result.Script);
            if (result.Success) {
                var cartNumber = $(document).find('#cartNo');
                if (!cartNumber) cartNumber = window.parent.document.find('#cartNo')
                cartNumber.html(result.Count);

                Localize();
                setTimeout(function () {
                    document.location.href = url ? url : "/shop/cart";
                }, 1000);
            }
        },
        error: function () {
            alert("خطایی رخ داده است");
        }
    })
}

function checkSize() {
    var w = $(window).width();
    if (w <= 1024) {
        document.location = "/app/appHome";
    }
}

$(document).on('click', '.signup', function () {
    $('#SignUp').modal()
})

$(document).on('click', '.signin', function () {
    $('#SignIn').modal()
})

$(document).on('click', '#btn-login', function () {
    $.ajax({
        url: '/shop/Account/Login',
        type: 'post',
        data: $(document).find('#frm-login').serialize(),
        success: function (r) {
            eval(r.Script);
            if (r.Success == true) {
                setTimeout(function () {
                    toastr.remove();
                }, 1000);

                document.location.href = r.ReturnUrl;
                $('#SignIn').modal('hide');
            }
        }
    });
})

$(document).on('keydown', function (e) {

    if (e.shiftKey && e.altKey && e.keyCode == 68) {
        $.ajax({
            url: '/shop/main/resetcache',
            success: function (d) {
                if (d == true) {
                    document.location.href = "/simmain";
                }
            }
        })
    }
})

//Date
function setDate(a) {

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
        jalali
        document.getElementById(a).value = year + "/" + month + "/" + day;

    }
}

function copy(a) {
    var copyText = document.getElementById("short-link");
    copyText.select();
    copyText.setSelectionRange(0, 99999);

    document.execCommand("copy");
    $(a).html('<i class="fa fa-check"></i> کپی شد');

    setTimeout(function () {
        $(a).html('<i class="fa fa-copy"></i> کپی لینک');
    }, 1000)
}


function pay(st) {
    $.ajax({
        url: '/shop/cart/CreatePayment',
        type: 'post',
        beforeSend: function () {
            toastr.info('لطفاً چند لحظه منتظر بمانید', 'در حال درخواست');
        },
        success: function (r) {
            toastr.remove();
            eval(r.Script);
            postRefIdForBank(r.Html, r.ReturnUrl)
        }
    })
}

function TestPay(key) {
    $.ajax({
        url: '/shop/cart/TestPayment',
        type: 'post',
        data: {
            key
        },
        beforeSend: function () {
            toastr.info('لطفاً چند لحظه منتظر بمانید', 'در حال درخواست');
        },
        success: function (r) {
            toastr.remove();
            eval(r.Script);
            postRefIdForBank(r.Html, r.ReturnUrl)
        }
    })
}

function postRefIdForBank(RefId) {
    var form = document.createElement("form");
    form.setAttribute("method", "POST");
    form.setAttribute("action", 'https://bpm.shaparak.ir/pgwchannel/startpay.mellat');
    form.setAttribute("target", "_self");
    var hiddenField = document.createElement("input");
    hiddenField.setAttribute("name", "RefId");
    hiddenField.setAttribute("value", RefId);
    form.appendChild(hiddenField);
    document.body.appendChild(form);
    form.submit();
    document.body.removeChild(form);
}

$('.show-main-search').click(function () {
    $(document).find('#main-search-container').slideDown('1000');
})
$('.main-search-close').click(function () {
    $(document).find('#main-search-container').slideUp('1000');
})
$('.show-contact-info').click(function () {
    $(document).find('.main-contact-info').slideDown('1000');
})
$('.main-contact-close').click(function () {
    $(document).find('.main-contact-info').slideUp('1000');
})
function toggleChat(a) {
    $('#onlineSupport').fadeToggle(100);
    if ($(a).attr('data-display') === '0') {
        $(a).html('<i class="icofont-close blink" ></i>');
        $(a).attr('data-display', 1);
    }
    else {
        $(a).html('<i class="icofont-headphone-alt blink" ></i>');
        $(a).attr('data-display', 0);
    }

}


$('#popup-close').click(function (e) {
    $('#popup').fadeOut();
});
$('#popup').click(function (e) {
    $('#popup').fadeOut();
});

$(document).on("keypress", ".main-search", function (event) {
    if (event.keyCode == 13) {
        if ($(this).val() != '') {
            window.location.href = '/shop/product/Search/' + $(this).val();
        }
        event.preventDefault();
    }
});

var interval = 0;
$(document).on("keyup", "#mainsearch", function () {
    var value = $(this).val();
    clearTimeout(interval);
    interval = setTimeout(function () {
        GetDataSearch(value);
    }, 500)
})

function GetDataSearch(a) {
    $.ajax({
        url: '/home/search',
        type: 'post',
        data: { name: a },
        beforeSend: function () {
            $('.main-search-holder').slideDown();
            $('.main-search-holder').html('<div class="p-3"><img src="/Media/loading-a.gif" /></div>');
        },
        success: function (r) {
            if (r.count >= 1) {
                $('.main-search-holder').html(r.html);
            }
            else {
                $('.main-search-holder').html('<p class="p-3">موردی یافت نشد</p>');
                setTimeout(function () {
                    $('.main-search-holder').fadeOut();
                }, 500)
            }
        }
    })
}

var trigger = $('.hamburger'),
    overlay = $('.overlay'),
    isClosed = false;

trigger.click(function () {
    hamburger_cross();
});

function hamburger_cross() {

    if (isClosed == true) {
        overlay.hide();
        trigger.removeClass('is-open');
        trigger.addClass('is-closed');
        isClosed = false;
        $('.sidemenu').find("li").children().removeClass('view-sub-list');
        $('li.main-menu.sidemenu-cat').empty();
        $('.view-sub').remove();
    } else {
        overlay.show();
        trigger.removeClass('is-closed');
        trigger.addClass('is-open');
        isClosed = true;
        let m = document.getElementById("main-menu");
        let l = $('li.main-menu.sidemenu-cat').children().length;
        if (l <= 0) {
            $('li.main-menu.sidemenu-cat').append(m.innerHTML);
        }


        $('div#t-menu > .root li.root-level').prepend('<a class="view-sub" href="javascript:;"><i class="fal fa-plus-circle"></i></a>');
    }
}

$(document).on('click', 'a.view-sub', function () {

    $(this).parent().parent().find("li").children().removeClass('view-sub-list');
    $(this).parent().find('.sub-list').toggleClass('view-sub-list');
})

$('[data-toggle="offcanvas"]').click(function () {
    $('#wrapper').toggleClass('toggled');
});

//var chat = $.connection.checkMessage;

function openChat() {
    var chk = '@Request.IsAuthenticated';
    if (chk == 'False' ? false : true) {
        //let data = [{
        //    title: '<span class="fa fa-circle blink text-success"></span> گفتگوی آنلاین  ',
        //    html: '<iframe frameborder="0" id="iframe" scrolling="no" src="/support" style="width:100%;height:100%" height="100%" width="960"></iframe>',
        //    width: 600,
        //    height: 700
        //}];

        //PopupChat(data);

        //window.open('/support', '_blank');


    }
    else {
        $('#SignIn').modal();
    }
}

$(document).find('#sendmessage').click(function () {
    sendMessage();
});

$(document).find('.close-btn').click(function () {
    chat.client.onDisConnected(true);
});

$(document).on('keypress', '#chatMessage', function (event) {
    if (event.keyCode == 13) {
        sendMessage();
        event.preventDefault();
    }
});

function sendMessage() {
    chat.server.connect();
    chat.server.send($('#chatMessage').val(),
        $('input[name="RecipientId"]').val(),
        $('input[name = "SenderId"]').val(), "client");


    $(".chat-body").animate({ scrollTop: $(".chat-body")[0].scrollHeight }, 1000);
    $('#chatMessage').val('').focus();
}

function getAllMessages() {
    $.ajax({
        url: '/shop/support/start',
        type: 'GET',
        dataType: 'html'
    }).success(function (result) {
    }).error(function () {

    });

}


function setCookie(cname, cvalue, exmins) {
    var d = new Date();
    d.setTime(d.getTime() + (exmins * 60 * 1000));

    var expires = "expires=" + d.toGMTString();
    document.cookie = cname + "=" + cvalue + ";" + expires + ";path=/";
}

function getCookie(cname) {
    var name = cname + "=";
    var decodedCookie = decodeURIComponent(document.cookie);
    var ca = decodedCookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            return c.substring(name.length, c.length);
        }
    }
    return "";
}

///main serch


var interval = 0;
$(document).on("keyup", ".main-search", function () {
    var value = $(this).val();
    clearTimeout(interval);
    interval = setTimeout(function () {
        GetDataSearch(value);
    }, 500)
})

function GetDataSearch(a) {
    $.ajax({
        url: '/home/search',
        type: 'post',
        data: { txt: a },
        beforeSend: function () {
            $('.products').html('<div class="p-3"><img src="/Media/loadingAnimation.gif" /></div>');
        },
        success: function (r) {
            if (r.count >= 1) {
                $('.products').html(r.html);
            }
            else {
                $('.products').html('<p class="p-3">موردی یافت نشد</p>');

            }
        }
    })
}