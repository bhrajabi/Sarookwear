//ارزش خرید
$(document).on('click', 'ul.Buy_Score li', function () {

    if (CheckResult == true) {

        return false;
    }
    var currentId = $(this).attr('data-id');
    setScore(currentId, 'Buy');

})

//کیفیت ساخت
$(document).on('click', 'ul.Quality_Score li', function () {
    if (CheckResult == true) {

        return false;
    }
    var currentId = $(this).attr('data-id');
    setScore(currentId, 'Quality');

})

//امکانات و قابلیتها
$(document).on('click', 'ul.Tools_Score li', function () {
    if (CheckResult == true) {

        return false;
    }
    var currentId = $(this).attr('data-id');
    setScore(currentId, 'Tools');

})
//طراحی
$(document).on('click', 'ul.Design_Score li', function () {
    if (CheckResult == true) {

        return false;
    }
    var currentId = $(this).attr('data-id');
    setScore(currentId, 'Design');

})

$('#RegsiterScore').click(function () {

    var ItemId = $(this).attr('data-id');
    var Buy_Score = $('#Buy_Score').val();
    var Quality_Score = $('#Quality_Score').val();
    var Tools_Score = $('#Tools_Score').val();
    var Design_Score = $('#Design_Score').val();
    $('.sendCommentLoading').css('display', 'inherit');

    $.ajax({
        url: '/Comments/RegisterScore',
        type: 'post',
        datatype: 'json',
        data: { ItemId: ItemId, Buy_Score: Buy_Score, Quality_Score: Quality_Score, Tools_Score: Tools_Score, Design_Score: Design_Score },
        success: function (result) {
            if (result.Success == true) {
                $('#RegsiterScore').remove();
                CheckScoreIsRegistered();
                $('.sendCommentLoading').remove();
            }
        }
    })

})

function setScore(currentId, elementId) {

    var itemLenght = $('ul.' + elementId + '_Score').children();

    var nulItem = itemLenght.length - currentId;

    for (var i = 1, j = 1; i <= currentId; i++) {

        var thisElement = $('#' + elementId + '-' + i);

        thisElement.addClass("CurrentItemScore");
        thisElement.removeClass("NotSetYet");
        thisElement.removeClass("NotSelected");
        thisElement.html("");

        j++;
    }

    var slectedItem = '<span class="selectScore">' + currentId + '</span>';
    $('#' + elementId + '-' + (j - 1)).html("");
    $('#' + elementId + '-' + (j - 1)).append(slectedItem);

    for (var i = itemLenght.length; i >= currentId; i--) {

        var thisElement = $(itemLenght[i]);

        thisElement.addClass("NotSelected");

        thisElement.css("background", "#e2e2e2");
        thisElement.html("");
    }
    $('#' + elementId + '_Score').val(currentId);
}

$(function () {

    CheckScoreIsRegistered();

})

var CheckResult;

$(document).on('click', "#sendComment", function () {
    $('html, body').animate({
        scrollTop: $("#SendUserComment").offset().top
    }, 'slow');
});

function CheckScoreIsRegistered() {

    $('div.scoreItems .form-group').css('display', 'none');
    $('div.scoreItems .ScoreLoading').css('display', 'block');

    //$('#CommentInput').addClass('disabled');
    //$('#Comment_ItemComment').attr('disabled', 'disabled');
    //$('#sendComment').attr('disabled', 'disabled');



    BuyId = $('#Buy_Score').val();

    if (BuyId != undefined) {
        setScore(BuyId, 'Buy');
    }

    QualityId = $('#Quality_Score').val();

    if (QualityId != undefined) {
        setScore(QualityId, 'Quality');
    }
    ToolsId = $('#Tools_Score').val();

    if (ToolsId != undefined) {
        setScore(ToolsId, 'Tools');
    }
    DesignId = $('#Design_Score').val();

    if (DesignId != undefined) {
        setScore(DesignId, 'Design');
    }

    var ItemId = $('#ItemID').val();

    $.ajax({
        url: '/Comments/CheckScore',
        type: 'POST',
        dataType: 'JSON',
        data: { ItemId: ItemId },
        success: function (result) {
            if (result.Success == true) {
                CheckResult = true;
                $('.score li').css('cursor', 'default');
                $('div.scoreItems .form-group').css('display', 'block');
                $('div.scoreItems .ScoreLoading').remove();
                //$('#CommentInput').removeClass('disabled');
                //$('#Comment_ItemComment').removeAttr('disabled')
                //$('#sendComment').removeAttr('disabled')
            }
            else {
                $('div.scoreItems .form-group').css('display', 'block');
                $('#RegsiterScore').css('display', 'inherit');
                $('div.scoreItems .ScoreLoading').remove();
                //$('#CommentInput').addClass('disabled');
                //$('#Comment_ItemComment').attr('disabled', 'disabled');
                //$('#sendComment').attr('disabled', 'disabled');
                $('.CurrentItemScore').addClass('NotSetYet');
                $('.CurrentItemScore .selectScore').addClass('NotSetYet');

            }
        }

    });

}




