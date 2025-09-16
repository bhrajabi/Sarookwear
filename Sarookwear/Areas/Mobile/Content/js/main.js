
var menuIsShow = false;
var prevUrl = [];


function showMenu() {
    $(document).find('#main-menu').slideToggle();
    handleMenu();
}

function handleMenu() {
    if (menuIsShow) {
        menuIsShow = false;
        $(document).find('#menu-icon').attr('src', '/Areas/Mobile/Content/img/cats-close.png');
    }
    else {
        menuIsShow = true;
        $(document).find('#menu-icon').attr('src', '/Areas/Mobile/Content/img/cats-open.png');
    }
}

function cartUp(x, productId, varId) {
    var inpt = $(x).parent().find('input');
    var curent_val = parseInt($(inpt).val());
    $(inpt).val(curent_val + 1);
    var new_count = $(inpt).val();
    UpdateCart(productId, new_count, varId, '/mobile/mcart');
}

function cartDown(x, productId, varId) {
    var inpt = $(x).parent().find('input');
    var curent_val = parseInt($(inpt).val());
    if ((curent_val - 1) == 0) return;
    $(inpt).val(curent_val - 1);
    var new_count = $(inpt).val();
    UpdateCart(productId, new_count, varId, '/mobile/mcart');
}

function continueCartHandler() {

}

function moveToNext(input, nextInputId) {
    if (input.value.length === input.maxLength) {
        document.getElementById(nextInputId).focus();
    }
}

function onComplete(input) {
    
}

$(function () {
    var captchas = document.getElementsByClassName('captcha-container');

    for (var i = 0; i < captchas.length; i++) {

        var img = $(captchas[i]).find('.captcha-image');
        captchaApi.reloadCaptcha().then(result => {
            img.attr('src', result);
        }).catch()
    }

    $.validator.setDefaults({
        ignore: [],
    });

    $('#loadingSpinner').hide();

    $('a').click(function (event) {
        if ($(this).hasClass("showMenu")) return;
        if ($(document).find('.lSNext')) return;
        if ($(document).find('.lSPrev')) return;
        if ($(document).find('.lSPager li a')) return;
        if ($(this).hasClass("showMenu")) return;
        $('#loadingSpinner').show();
    });

    $(document).ajaxStop(function () {
        $('#loadingSpinner').hide();
    });

    
})



function login() {
    $('#LoginModal').modal();
    $(document).find('#main-menu').hide();
}

function requestVerifyCode(elem) {

    var data = $(elem).parents().find('form').serialize();

    $(elem).prop('disabled', true);
    accountApi.requestCode(data)
        .then((result) => {
            countdown(result.Expiry);

            $('.modal').modal('hide');
            $('#VerifyCodeModal').modal();

            $('#VerifyCodeModal').find('#maskedPhoneNumber').text(result.MaskedPhoneNumber);
            $('#VerifyCodeModal').find('#phoneNumber').val(result.PhoneNumber);
            $('#VerifyCodeModal').find('#key').val(result.Key);
            $('#VerifyCodeModal').find('#expiry').text(result.Expiry);
        })
        .catch((x) => {
            notify.error(x);
            $(elem).prop('disabled', false);
        })
}

function onVerifyCode(elem) {

    var code1 = $("#input1").val();
    var code2 = $("#input2").val();
    var code3 = $("#input3").val();
    var code4 = $("#input4").val();
    var code5 = $("#input5").val();
    if (!code1 || !code2 || !code3 || !code4 || !code5) {
        notify.error("کد را بدرستی وارد نمایید")
    }
    var code = code5 + code4 + code3 + code2 + code1;

    var phoneNumber = $('#VerifyCodeModal').find('#phoneNumber').val();
    var key = $('#VerifyCodeModal').find('#key').val();

    $(elem).prop('disabled', true);
    accountApi.verifyCode({ code, phoneNumber, key })
        .then(() => document.location.reload())
        .catch((x) => {
            notify.error(x);
            $(elem).prop('disabled', false);
        })
}

function reloadCaptcha(elm) {
    var img = $(elm).parent().find('.captcha-image');
    $(elm).prop('disabled', true);
    captchaApi.reloadCaptcha().then(result => {
        img.attr('src', result);
        $(elm).prop('disabled', false);
    }).catch(() => $(elm).prop('disabled', false));
}

function countdown(seconds) {
    let interval = setInterval(() => {
        $('#VerifyCodeModal').find('#expiry').text(seconds);
        seconds--;
        if (seconds < 0) {
            clearInterval(interval);
            location.reload();
        }
    }, 1000);
}


function saveProfile(data, elem) {
    $(elem).prop('disabled', true);
   
    accountApi.updateProfile(data)
        .then(() => {
            notify.success('تغییرات با موفقیت ثبت شد.')
            $(elem).prop('disabled', false);

            var t = getUrlVars()["url"];
            if (t === 'cart') {
                document.location.href = '/mobile/cart/view';
            }
        })
        .catch((x) => {
            notify.error(x);
            $(elem).prop('disabled', false);
        })
}

function getUrlVars() {
    var vars = [], hash;
    var hashes = window.location.href.slice(window.location.href.indexOf('?') + 1).split('&');
    for (var i = 0; i < hashes.length; i++) {
        hash = hashes[i].split('=');
        vars.push(hash[0]);
        vars[hash[0]] = hash[1];
    }
    return vars;
}

function gotoPayment(elem) {
    $(elem).prop('disabled', true);

    cartApi.createPayment().then((result) => {
        notify.success('درحال ارتباط با درگاه بانک')
        postRefId(result.RefId)
    }).catch((x) => {
        notify.error(x);
        $(elem).prop('disabled', false);
    });
}

function postRefId(RefId) {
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

function showSubMenu(a) {
    $(document).find('.children').slideUp();

    $(a).parent().parent().find('.children').slideToggle();
}