function SetOrderableFiled() {
    var orderIndex = 1;
    $(".sortable").each(function (index) {
        $(this).html('<a href="#" data-index=' + orderIndex + ' data-condition="1">' + $(this).text() + '</a>');
        orderIndex++;
    });
}
$('.popup_list_form').submit(function (e) {
    e.preventDefault();
    return false;
});
$('#list-form').submit(function (e) {
    e.preventDefault();
    return false;
});
//Search in PopUp
var interval = 0;
$(document).on("keyup", ".popup_search_text", function () {
    clearTimeout(interval);
    interval = setTimeout(function () {
        GetData();
    }, 500)
})

//Change Item in per page
$(document).on("change", ".popup_page-size-holder", function () {
    GetData();
})

//Order List
$(document).on("click", ".popup_list_form .sortable > a", function () {
    $('#PupopGridOrderValue').val($(this).attr('data-index'));

    var getCondition = $('#PupopGridOrderCodition').val();

    if (getCondition == 1) {
        $('#PupopGridOrderCodition').val(2);
    }
    else {
        $('#PupopGridOrderCodition').val(1);
    }
    GetData();
})
//Change Page
$(document).on("click", ".popup_list_form .pages .pagination li a", function () {
    $('.popup_list_form #pageNO').val($(this).attr('data-no'));
    var checkForm = $('.popup_list_form');
    GetData();
})

var _title, _url, _callBackUrl, _callBackElement, _callBackHiddenElement, _data_id, _data_UnitId, _data_UnitName;

function Popup(title, url, callBackElement, callBackHiddenElement, data_id, data_UnitId, data_UnitName) {

    _title = title;
    _url = url;
    _callBackElement = callBackElement;
    _callBackHiddenElement = callBackHiddenElement;
    _data_id = data_id;
    _data_UnitId = data_UnitId;
    _data_UnitName = data_UnitName;
    _PopupId = 0;
    ShowPopup();
    _gridListUrl = url.replace('/', '');
    $('.popup_list_form #pageNO').val(1);
    $('.popup_list_form .popup_search_text').val('');

}

function OPM(callBackElement, url, title, f) {
    _callBackElement = callBackElement;
    var width = window.innerWidth;
    var height = window.innerHeight;


    $("#FileManager").dialog({
        modal: true,
        height: height - 50,
        width: width - 200,
    });

    $('.ui-dialog-titlebar-close').html('×');

    $('.ui-dialog-title').html(title);

    $.ajax({
        url: '/cpanel/' + url,
        type: 'post',
        data: { path: '/Media' },
        beforeSend: function () {
            $('.before_loading').fadeIn();
            $(".form-holder").empty();
        },
        success: function (r) {
            $('.before_loading').fadeOut();
            $(".form-holder").html(r);
        }
    })

    $('#FileManager').css('display', 'block');

}

function Modal(url, title) {

    var width = window.innerWidth;
    var height = window.innerHeight;

    $(".dialog-list").empty();

    $("#PopupModal").dialog({
        modal: true,
        height: height - 50,
        width: width - 200,
    });

    $('.ui-dialog-titlebar-close').html('×');

    $('.ui-dialog-title').html(title);

    $("#PopupModal").html('<iframe src="' + url + '"style="height:100%;width:100%;border:none;overflow:hidden;"></iframe>');

    $('#PopupModal').css('display', 'block');

}


$('#popup-window').append(
    '<div class="loader outer" style="display: none">' +
    '<div class="middle">' +
    '<div class="inner">' +
    '<img src="/Content/Images/loading.gif" width=50 /><span>در حال بارگذاری...</span>' +
    '</div>' +
    '</div>' +
    '</div>'
);

function ShowPopup() {

    var width = window.innerWidth;
    var height = window.innerHeight;
    $(".dialog-list").empty();

    $('#popup-window').dialog({
        modal: true,
        height: height - 50,
        width: width - 200,
    });

    $(".ui-dialog-title").attr('title', _title);
    $('.ui-dialog-titlebar-close').html('×');
    $('.ui-dialog-title').html(_title);
    //$(".dialog-loading").html("درحال بارگذاری...");
    $(".dialog").css('display', 'block');
    if (_data_id != null || _data_id != undefined) {
        $('.popup_list_form').append('<input type="hidden" name="data_Id" id="data_Id" value="' + _data_id + '" />');
    }
     GetData();
}

function GetData() {

    $.ajax({
        url: '/cpanel/' + _url,
        type: 'post',
        data: $('.popup_list_form').serialize(),
        beforeSend: function () {
            $('.popup_list_form').addClass('disabled-form');
            $('.loader').fadeIn(400);
            $(".dialog-list").empty();
        },
        success: function (result) {
            $(".dialog-loading").hide();
            $(".dialog-list").html(result.List);
            $(".dialog .pages").html(result.Paging);
            $(".dialog .dialog-top").html(result.Top);
            $('.popup_list_form').removeClass('disabled-form');
            $('.loader').fadeOut(400);

            Localize();
            SetOrderableFiled();
        }
    });
}

$(document.body).on('click', '.table-body tr', function () {
    $('.table-body tr').removeClass('selected-row');
    $(this).addClass('selected-row');
})


$(document.body).on('dblclick', '.table-body tr', function () {

    _PopupId = $(this).find('td.identity').attr('data-id');
    _PopupStringValue = $(this).find('td.identityName').attr('data-value');

    $('#' + _callBackElement).attr('value', _PopupStringValue);
    $('#' + _callBackHiddenElement).attr('value', _PopupId);

    data_UnitId = $(this).find('td.identityUnit').attr('data-unitid');
    data_UnitName = $(this).find('td.identityUnit').attr('data-value');

    $('#' + _data_UnitName).attr('value', data_UnitName);
    $('#' + _data_UnitId).attr('value', data_UnitId);

    _gridListUrl = '';

    $('#popup-window').dialog("close");

})

$(document.body).on('dblclick', 'ul.main li.filemanager-file a.filemanger-files', function () {

    _FileManagerSelectedPath = $(this).attr('data-url');

    $('#' + _callBackElement).val(_FileManagerSelectedPath);
    $('#_' + _callBackElement).attr('src',_FileManagerSelectedPath);

    $("#FileManager").dialog('close');

})


$(document.body).on('dialogclose', '#popup-window', function (event) {
    $('#' + _callBackElement).select();
    _url = undefined;
    //if (_PopupId != undefined || _PopupId > 0) {


    //    var url = _url + '/FindObject';
    //    //Categories
    //    $.ajax({
    //        url: url,
    //        type: 'post',
    //        data: { id: _PopupId },
    //        success: function (result) {
    //            console.log(result);
    //            if (result != null) {
    //                $('#' + _callBackElement).attr('value', result.Name);
    //                $('#' + _callBackHiddenElement).attr('value', result.Id);
    //            }
    //        }
    //    });
    //}

});

/*******************************/

function ViewProductInfo(url) {

    $('.detaile_dialog').html('<iframe style="margin:0px;padding:0px;overflow:hidden" src=' + url + '></iframe>');

    $(".detaile_dialog").dialog({
        modal: true,
        height: height - 200,
        width: width - 200,
        show: {
            effect: 'fade',
            duration: 200
        },
        hide: {
            effect: 'fade',
            duration: 200
        }
    });

    $(".ui-dialog-title").attr('title', _title);
    $('.ui-dialog-titlebar-close').html('×');
    $('.ui-dialog-title').html(_title);
}

$(document.body).on('dialogclose', '#details-popup-window', function (event) {
    $(this).empty();
});

////////////////////////////////////////////////

//File manager
$(document).on('click', '.directory', function () {
    var path = $(this).attr('data-url');
    load(path);
})
function load(a) {
    $.ajax({
        url: '/cpanel/filemanager',
        type: 'post',
        data: { path: a },
        beforeSend: function () {
            $('.before_loading').fadeIn();
        },
        success: function (r) {
            $('.before_loading').fadeOut();
            $('.form-holder').html(r);
        }
    })
}
$(document).on('click', '#add-file', function () {
    $.ajax({
        url: '/cpanel/FileManager/AddFile',
        type: 'post',
        data: $(document).find('#AddFileForm').serialize(),
        beforeSend: function () {
            $('.before_loading').fadeIn();
        },
        success: function (r) {
            $('.before_loading').fadeOut();
            $('.form-holder').html(r);
            $('.modal-backdrop').fadeOut();
        }
    })
})
$(document).on('click', '#upload-file', function () {

    var form = new FormData();

    form.append('path', $('input[name="path"]').val());

    //var totalfiles = document.getElementById('form-file').files.length;

    //for (var index = 0; index < totalfiles; index++) {
    //    form.append("files", document.getElementById('form-file').files[index]);
    //}
    for (var i = 0; i < $('#form-file')[0].files.length; i++) {
        form.append('files', $('#form-file')[0].files[i]);
    }
   


    $.ajax({
        url: '/cpanel/FileManager/Upload',
        type: 'POST',
        data: form,
        processData: false,
        contentType: false,
        beforeSend: function () {
            $('.before_loading').fadeIn();
        },
        success: function (data) {
            $('.before_loading').fadeOut();
            $('.form-holder').html(data);
        }
    })
})
function getFile() {
    $('#upload_file').click();
}
$(document).on('change', '#upload_file', function () {
    if ($(this).val() != '') {
        UploadFile();
    }
})
function UploadFile() {
    var form = new FormData();

    form.append('path', $('input[name="path"]').val());

    form.append('files', $('#upload_file')[0].files[0]);

    $.ajax({
        xhr: function () {
            var xhr = new window.XMLHttpRequest();
            xhr.upload.addEventListener("progress", function (evt) {
                if (evt.lengthComputable) {
                    var percentComplete = ((evt.loaded / evt.total) * 100);
                    $(".progress-bar").width(parseInt(percentComplete) + '%');
                    $(".progress-bar").html(parseInt(percentComplete) + '%');
                }
            }, false);
            return xhr;
        },
        url: '/cpanel/FileManager/Upload',
        type: 'POST',
        data: form,
        contentType: false,
        cache: false,
        processData: false,
        beforeSend: function () {
            $('.before_loading').fadeIn();
        },
        success: function (data) {
            $('.before_loading').fadeOut();
            $('.form-holder').html(data);
        }
    })
}
function progress(e) {

    if (e.lengthComputable) {
        var max = e.total;
        var current = e.loaded;

        var Percentage = (current * 100) / max;
        $('.before_loading').find('#presentag').html(parseInt(Percentage)+'%');

        if (Percentage >= 100) {
            $('.before_loading').fadeOut();
        }
    }
}

$(document).on('click', '#add-directory', function () {
    $.ajax({
        url: '/cpanel/FileManager/AddDirectory',
        type: 'post',
        data: $(document).find('#addDirectoryForm').serialize(),
        beforeSend: function () {
            $('.before_loading').fadeIn();
        },
        success: function (r) {
            $('.before_loading').fadeOut();
            $('.form-holder').html(r);
            $('.modal-backdrop').fadeOut();
        }
    })
})
$(document).on('click', '.delete-category', function () {
    if (confirm('آیا برای حذف پوشه مطمئن هستید؟')) {

        var path = $(this).attr('data-url');
        var delete_item = $(this).attr('data-name');

        $.ajax({
            url: '/cpanel/FileManager/DeleteDirectory',
            type: 'post',
            data: { path: path, delete_item: delete_item },
            beforeSend: function () {
                $('.before_loading').fadeIn();
            },
            success: function (r) {
                $('.before_loading').fadeOut();
                $('.form-holder').html(r);
            }
        })
    }
    //$('#frm-main').submit();
})
$(document).on('click', '.delete-file', function () {
    if (confirm('آیا برای حذف فایل مطمئن هستید؟')) {
        var path = $(this).attr('data-url');
        var delete_item = $(this).attr('data-name');

        $.ajax({
            url: '/cpanel/FileManager/DeleteFile',
            type: 'post',
            data: { path: path, delete_item: delete_item },
            beforeSend: function () {
                $('.before_loading').fadeIn();
            },
            success: function (r) {
                $('.before_loading').fadeOut();
                $('.form-holder').html(r);
            }
        })
    }

})
$(document).on('click', '.view', function () {
    event.preventDefault();
    PopupCenter($(this).attr('data-url'), 'xtf', '800', '800');
})
$(document).on('click', '.download', function (e) {
    $.ajax({
        url: '/FileManager/Download',
        type: 'post',
        data: { path: $(this).attr('data-url') },
    });
});
function PopupCenter(url, title, w, h) {
    // Fixes dual-screen position                         Most browsers      Firefox
    var dualScreenLeft = window.screenLeft != undefined ? window.screenLeft : window.screenX;
    var dualScreenTop = window.screenTop != undefined ? window.screenTop : window.screenY;

    var width = window.innerWidth ? window.innerWidth : document.documentElement.clientWidth ? document.documentElement.clientWidth : screen.width;
    var height = window.innerHeight ? window.innerHeight : document.documentElement.clientHeight ? document.documentElement.clientHeight : screen.height;

    var left = ((width / 2) - (w / 2)) + dualScreenLeft;
    var top = ((height / 2) - (h / 2)) + dualScreenTop;
    var newWindow = window.open(url, title, 'scrollbars=yes, width=' + w + ', height=' + h + ', top=' + top + ', left=' + left);

    // Puts focus on the newWindow
    if (window.focus) {
        newWindow.focus();
    }
}
///////



