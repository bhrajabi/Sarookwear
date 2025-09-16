$(document).on('click', '.reloadCaptcha', function () {
    $.ajax({
        url: '/Home/CreateCaptcha',
        type: 'POST',
        datatype: 'JSON',
        beforeSend: function () {
            $('#loadingimg').css('display', 'inline-block')
        },
        success: function (Result) {
            if (Result !== null) {
                $('#captcha').attr('src', Result)
                $('#loadingimg').css('display', 'none')
            }
        }
    })
})
$(function () {

})

$(document).ready(function () {

    

    $(window).scroll(function () {
        if ($(this).scrollTop() > 200) {
            $('.scrollToTop').animate({ opacity: 1, display: 'block' }, 10);
        } else {
            $('.scrollToTop').animate({ opacity: 0, display: 'none' }, 10);
        }
        var item = document.getElementById('tabs-item');
        if ($(this).scrollTop() > 650 && item !== null) {
            $('#tabs-item').addClass('scroll-item');
            $('.navigation').css('display', 'none');
            //$('#menu-viewer').html('<span class="glyphicon glyphicon-align-justify"></span>');
        } else {
            $('#menu-viewer').empty();
            $('#tabs-item').removeClass('scroll-item');
            $('.navigation').css('display', 'block');
        }


    });

    $(document).on('click', 'a.newsItems', function () {
        var Id = $(this).attr('data-id');
        $.ajax({
            url: '/News/VisitedNumber',
            type: 'POST',
            datatype: 'JSON',
            data: "id=" + Id,
        })
    })

    $(document).on('click', 'a.sidebar-toggle', function () {
        $('#main-menu').toggleClass('main-menushow');
    })

    //$('#menu-viewer').click(function () {
    //    $('#menu-viewer span').toggleClass('glyphicon glyphicon-remove');
    //    $('#tabs-item').toggleClass('scroll-item');
    //})
    $(document).on('click', '.product-link', function () {
        $.ajax({
            url: '/Products/visited',
            type: 'post',
            data: { pid: $(this).attr('data-id') }
        })
    })

    $('#tabs-item li').click(function () {
        if ($(window).scrollTop() > 650) {
            $('html, body').animate({ scrollTop: 600 }, 500, "easeInOutCirc");

        }
    })

    //Click event to scroll to top
    $('.scrollToTop').click(function () {
        $('html, body').animate({ scrollTop: 0 }, 500, "easeInOutCirc");
        return false;
    });

    $('.v-k-image').click(function () {
        var url = $(this).attr('data-id');
        $('#v-t-image').animate({ opacity: 0, right: -500 }, 300, "easeInCirc", function () { document.getElementById('v-t-image').src = url });

        $('#v-t-image').animate({ opacity: 1, right: 0 }, 500, "easeInCirc");
        $('*').removeClass('b-image-selected')
        $(this).children('img:first').addClass('b-image-selected');

    })

    $(".menu-Root li.rootlevel").hover(

            function () {
                $(this).addClass('current');
            },
            function () {

                $(this).removeClass('current');
            }

            )
    $(".menu-second li.second-level").hover(

        function () {

            var bottom = '<div class="addBack"></div>';
            $('.addBack').remove();

            if ($(this).attr('data-item') === "1") {
                $(this).append(bottom);

            }

            $(this).addClass('selectedItem');
        },
        function () {

            $('.addBack').remove();
            $(this).removeClass('selectedItem');
        }

        )

    $(document).on('scroll', function () {

        if ($('.body').scrolltop >= 245) {

            $('#pageScroll').fadeIn(300);
        }
        else {
            $('#pageScroll').fadeOut(300)
        }
    });

    $('#btnLogin').click(function () {

        var userName = $('#UserName').val().trim();
        var password = $('#Password').val();
        var remmember = $('#RememberMe').val();
        if (userName.length > 0)
            $.ajax({
                //url: '/Home/Login',
                type: 'POST',
                datatype: 'json',
                data: "userName=" + userName + "&password=" + password + "&remmember=" + remmember,
                success: function (data) {
                    document.location.href = '/Home/Index';
                },
                errror: function myfunction() {
                    alert("ورود ناموفق!")
                }
            })

    })


    $('*').click(function () {
        $('.wikipopup').remove();
    })



    $(document).on('mouseover', 'a.wiki', function (e) {
        var showItem = '';
        var key = $(this).text();
        var id = $(this).attr('id');
        var p = $(this).position();

        $('.wikipopup').remove();

        var top = e.pageY + 'px';
        var left = e.pageX + 'px'

        $.ajax({
            url: '/Admin/getkey',
            datatype: 'json',
            type: 'POST',
            data: 'key=' + key.trim(),
            success: function (data) {

                var waiting = $('<div class="wikipopup ' + id + '"><img src="/Media/loading.gif" class="loading"/></div>').delay(3000);
                waiting.position().left = p.left;

                waiting.insertAfter($('#' + id));

                $('.' + id).remove();
                $('<div id="' + data[0].id + '" class="wikipopup ' + id + '" >' +
                    '<h3>واژه گان</h3><span class="btn wikiclose" data-id="' + data[0].id + '">×</span><hr>' +
                    '<div class="wikiTitle">' + data[0].title + '<img class="wikiImage" src="' + data[0].img + '" ></div>' +

                    '<div>' + data[0].content + '<div>' +
                    '</div>'
                    ).insertBefore($('#' + id)).css({ top: ($('#' + id)).height(), left: left - ($('#' + id)).width() }).show();



            },
        });

    })

    $(document).on('click', '.wikiclose', function () {
        var id = $(this).attr('data-id');
        $('#' + id).remove();
    })

    ///Add To Cart

    $(document).on('click', '.AddToCart', function (e) {
        e.preventDefault();
        var ProductId = $(this).attr('data-id');
        $.ajax({
            url: '/Home/AddToCart',
            data: { Id: ProductId, Count: 1 },
            type: 'POST',
            datatype: 'JSON',
            success: function (result) {
                if (result !== null) {
                    $('#cart').html(result.Html);
                    eval(result.Script);
                }

            },
            error: function () {
                alert("خطایی رخ داده است");
            }

        })

    })

    //Change count in basket
    $(document).on('change', '#item_Count', function () {
        var ProductId = $(this).attr('productId');
        var count = $(this).val();

        $.ajax({
            url: '/Home/AddToCart',
            data: { Id: ProductId, Count: count },
            type: 'POST',
            datatype: 'json',
            success: function (result) {
                if (result !== null) {
                    //$('#cart').html(result.Html);
                    //eval(result.Script);
                    window.location = '/Home/Basket';
                }
            },
            error: function () {
                alert("خطایی رخ داده است");
            }

        })
    })

    //delete of basket
    $(document).on('click', 'img.deleteProduct', function () {

        var ProductId = $(this).attr('data-id');
        var img = $(this);
        $.ajax({
            url: '/Home/RemoveCart',
            data: { Id: ProductId },
            type: 'POST',
            datatype: 'json',
            success: function (result) {
                if (result !== null) {
                    img.parent().parent().remove();
                    $('#cart').html(result.Html);
                    eval(result.Script);
                }
            },
            error: function () {
                alert("خطایی رخ داده است");
            }

        })
    })

    //Add to Favorite
    $(document).on('click', '.AddFavorite', function (e) {
        e.preventDefault();
        var ProductId = $(this).attr('data-id');
        $.ajax({
            url: '/Home/AddToFavorite',
            data: { Id: ProductId, Count: 1 },
            type: 'POST',
            datatype: 'JSON',
            success: function (result) {
                if (result !== null) {
                    $('#Favorite').html(result.Html);
                    eval(result.Script);
                }

            },
            error: function () {
                alert("خطایی رخ داده است");
            }

        })
    })

    //delete of basket
    $(document).on('click', 'img.deletefavorit', function () {

        var ProductId = $(this).attr('data-id');
        var img = $(this);
        $.ajax({
            url: '/Home/RemoveFavorite',
            data: { Id: ProductId },
            type: 'POST',
            datatype: 'json',
            success: function (result) {
                if (result !== null) {
                    img.parent().parent().remove();
                    $('#Favorite').html(result.Html);
                    eval(result.Script);
                }
            },
            error: function () {
                alert("خطایی رخ داده است");
            }

        })
    })

    //Load Product Page Filter

    //$('[data-toggle="tooltip"]').tooltip();
    //Chat
    $('#cView').click(function () {
        if (checkHeight === 1) {
            checkHeight = 0;
            $('#chat').css('height', '300px');
            $('#cView').addClass("glyphicon glyphicon-chevron-down");
        }
        else {
            checkHeight = 1;
            $('#chat').css('height', '30px');
            $('#cView').addClass("glyphicon glyphicon-chevron-up");
        }
    });

    //Zoom
    $("#Master").elevateZoom({
        responsive: true,
        constrainType: "height",
        constrainSize: 400,
        zoomType: "lens",
        lensShape: "round",
        lensSize: 250,
        containLensZoom: true,

    });


    //Alert Close

    $("#alert").fadeTo(5000, 500).delay(2000).slideUp(500, function () {
        $("#alert").alert('close');
    });

})

$('#pageScroll').on('click', function () {
    $('html, body').stop().animate({
        scrollTop: 0
    }, 500, 'linear');
    return false;
});

//////
var checkHeight = 1;

function Sroller(d, a, b, c) {
    $('.' + d).slick({
        slidesToShow: a,
        slidesToScroll: b,
        autoplay: c,
    });
}

function lightSlider(d, a, b, c) {
    $(d).lightSlider({
        item: a,
        auto: c,
        loop:c,
        slideMove: b,
        easing: 'cubic-bezier(0.25, 0, 0.25, 1)',
        speed: 600,
        pager: false,
    });
}

//Search
$('input[name=search]').change(function () {

    serachStr = $('input[name=search]').val();

    var NumberOfPage = $("#number").val();//Product Number in each page
    var _pageIndex = currentPage = parseInt($("#PageIndex").val());

    $('#ProductList').html('<img src="/Media/loading.gif" class="loading"/>' + 'لطفا تا بارگذاری اطلاعات صبر نمایید...');
    jQuery.ajax({
        url: '/Products/Search',
        type: "POST",
        dataType: "json",
        data: "pageIndex=" + _pageIndex + "&productNumber=" + NumberOfPage + "&searchStr=" + serachStr + "&available=" + availabel,
        success: function (data) {
            total = data.total
            displayData(data.tblProduct);
        },
        error: function (errdata, errdata1, errdata2) { $('#ProductList').html("خطا در ارسال اطلاعات به سرور" + errdata.responseText); }
    });
});


var getID = document.getElementsByClassName('breadcrumb')[0];

//Compare checkbox Visibility
$(document).on('mouseover', '.itemlist', function () {
    $('#compare_' + $(this).attr('data-id')).css('display', 'block');

});

$(document).on('mouseout', '.itemlist', function () {
    $('#compare_' + $(this).attr('data-id')).css('display', 'none');

});
//


$(document).on('click', ".compareDown", function () {

    $('#compareList').slideDown("slow");
    $('.compareDown').css('display', 'none');


});

$(document).on('click', ".compareSlidUp", function () {
    $('#compareList').slideUp("slow", function () {
        $('.compareDown').css('display', 'block');
    });


});

$('.current').css('pointer-events', 'none');



var copmareholder = null;
var items;
var comItems = [];
var groupName = 0;
var groupNameHolder = 0;
var CompareItems = '';
var compareListNumber = 0;
_newsid = 0;
_yearName = '';
var S_co = '';
var S_colors = '';
var colorName = null;
var name = '';
var flag = false;
var gid = 0;
var total = null;
var currentPage = null;
var availabel = false;
var serachStr = '';
var sortBy = 0;
var sortMode = 0;
var minPrice = 0;
var maxPrice = 0;

/////
//Group Filter
function loadFilter() {
    var chektype = "";
    $('#pGroupmain').empty();
    $('#pGroupmain').append('<div id="pGroup" class="phide"></div>');

    $.ajax({
        url: '/Products/getGroupsName',
        type: "GET",
        dataType: "json",
        success: function (data) {
            for (var i = 0; i < data.length; i++) {
                var selected = Boolean(data[i].selected);
                if (selected === true)
                    chektype = "checked";
                else
                    chektype = "";

                //if (i < 5)
                $('#pGroup').before('<li><label class="checkbox-label"><input type="checkbox" id="item-g' + data[i].groupId + '" name="' + data[i].groupName + '" value="' + data[i].groupId + '" ' + chektype + ' /><span class=gtitle>' + data[i].groupName + '</span></lable></li>');
                //else {
                //    $('#pGroup').append('<li><input type="checkbox" id="item-g' + data[i].groupId + '" name="' + data[i].groupName + '" value="' + data[i].groupId + '" ' + chektype + ' /><span class=gtitle>' + data[i].groupName + '</span></li>');
                //    $("#pGroupItems").addClass("pmore");
                //}

                if (selected === true)
                    $('#pfilter').append('<li  id="item' + data[i].groupId + '"><div class="item">' + data[i].groupName + '<span id="item-b/' + data[i].groupId + '"  class="bclose" name="' + data[i].groupName + '"></span></div></li>')
            }
        },
        error: function (errdata, errdata1, errdata2) { $('#pGroupmain').html("خطا در ارسال اطلاعات به سرور" + errdata.responseText); }
    });
}

//Zoom Plugin

//Product Tecnical

function getProductTechnical(a, b, c) {

    $.ajax({
        url: '/Products/getGroupSpec',
        type: 'POST',
        datatype: 'json',
        data: "groupId=" + a,
        success: function (data) {

            var specitem = data.split(',');

            var productTec = c.split(',');
            var productsTecSpan = '';
            var rowmode = 'odd';
            $('#TecHolder').empty();
            for (var m = 0; m < specitem.length; m++) {

                if (productTec[m] === 'دارد') {
                    productsTecSpan = '<img src="/Media/public/yes.png" />';
                }
                else if (productTec[m] === 'ندارد') {
                    productsTecSpan = '<img src="/Media/public/no.png" />';
                }
                else
                    productsTecSpan = productTec[m];

                var xx = productsTecSpan.split('@');
                var style = '';
                if (xx.length > 1) {
                    style = xx[1];
                }

                $('#TecHolder').append('<tr class="' + rowmode + '"><td class="title" >' + specitem[m] + '</td><td><pre style="' + style + '">' + xx[0] + '</pre></td></tr>');

                if (rowmode === 'odd')
                    rowmode = 'even';
                else if (rowmode === 'even')
                    rowmode = 'odd';
            }
        }, error: function () {
            $('#TecHolder').empty();
        }

    });
}

//Extra Download
function getProductDownload(a) {
    $.ajax({
        url: '/Products/getProductDownaload',
        type: 'POST',
        datatype: 'json',
        data: "pid=" + a,
        success: function (data) {
            for (var i = 0; i < data.length; i++) {
                $('#tblDownload').append('<p> <i class="fa fa-download"></i> <a class="product-attach" href="' + data[i].link + '">' + data[i].title + '</a></p>')
            }

        }

    })
}
//Related Product

function RelatedProduct(a) {

    $('#relatedProducts').css('display', 'block');

    $.ajax({
        url: '/Products/getProductList',
        type: 'POST',
        datatype: 'json',
        data: "pid=" + a,
        success: function (data) {
            for (var i = 0; i < data.length; i++) {

                var discount = data[i].discount;
                var discount_span = '';
                if (discount !== null) {
                    discount_span = '<span class="glyphicon glyphicon-tag discount">' + discount + '</span>';
                }

                var price = data[i].newPrice;
                var price_span = '';
                if (price !== null) {
                    price_span = '<h6 class="price">' + data[i].newPrice.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ' تومان </h6>';
                }

                var pstar = '<div class="productStar" style="bottom:15px;"> <span class="starNumber"> ' + data[i].score + ' </span>';
                var stars = '';

                for (var j = 5; j >= 1; j--) {

                    if (j <= parseInt(data[i].score)) {
                        stars += '<span class="starIamge-main set-main"></span>';
                    }
                    else {
                        stars += ' <span class="starIamge-main noset-main"></span>';
                    }
                }

                pstar = pstar + stars + '</div>';

                $('#related').append(

                    '<div title="' + data[i].name + '" class="Items">' +

                                '<a class="product-link" href="/Products/Info/' + data[i].aliasname + '" data-id=' + data[i].id + '><br>' +
                                   discount_span +
                                    '<img class="standard-image" data-u="image" src="' + data[i].thumbnileImage + '" />' +
                                    '<div class="scrolltxt">' +
                                    '<h6 class="scrolltitle" style="text-align:center; text-overflow:ellipsis;text-wrap:none;">' + data[i].name + '</h6>' +
                                    pstar +
                                    //price_span +
                                    '<div>' +
                                '</a>' +
                    '</div>'

                    );

            }

            $('#related').slick({
                infinite: false,
                speed: 350,
                slidesToShow: 5,
                slidesToScroll: 5,
                responsive: [
                  {
                      breakpoint: 1024,
                      settings: {
                          slidesToShow: 5,
                          slidesToScroll: 5,
                          infinite: true,
                      }
                  },
                  {
                      breakpoint: 600,
                      settings: {
                          slidesToShow: 2,
                          slidesToScroll: 2
                      }
                  },
                  {
                      breakpoint: 480,
                      settings: {
                          slidesToShow: 1,
                          slidesToScroll: 1
                      }
                  }
                ]
            });
        },
        error: function (errdata, errdata1, errdata2) { $('#related').html("خطا در ارسال اطلاعات به سرور"); }

    });

}

//Print
function ContentPrint(a, b) {
    var contents = $("." + a).html();
    var frame1 = $('<iframe />');
    frame1[0].name = "frame1";
    frame1.css({ "position": "absolute", "top": "-1000000px" });
    $("body").append(frame1);
    var frameDoc = frame1[0].contentWindow ? frame1[0].contentWindow : frame1[0].contentDocument.document ? frame1[0].contentDocument.document : frame1[0].contentDocument;
    frameDoc.document.open();
    //Create a new HTML document.
    frameDoc.document.write('<html><head><title>' + b + '</title>');
    frameDoc.document.write('</head><body>');
    //Append the external CSS file.
    frameDoc.document.write('<link href="/Content/Site.css" rel="stylesheet" type="text/css" />');
    //Append the DIV contents.
    frameDoc.document.write(contents);
    frameDoc.document.write('</body></html>');
    frameDoc.document.close();
    setTimeout(function () {
        window.frames["frame1"].focus();
        window.frames["frame1"].print();
        frame1.remove();
    }, 500);
};

//Like 

$(document).on('click', '.like', function () {

    var ItemId = $(this).attr('data-id');

    $.ajax({

        url: '/Comments/LikeComment',
        type: 'POST',
        datatype: 'JSON',
        data: { Id: ItemId },
        success: function (result) {
            if (result.Success === true) {
                $('#likeItem-' + ItemId).html(result.Html);
            }
        },

    });

})

//DisLike
$(document).on('click', '.dislike', function () {

    var ItemId = $(this).attr('data-id');

    $.ajax({

        url: '/Comments/DisLikeComment',
        type: 'POST',
        datatype: 'JSON',
        data: { Id: ItemId },
        success: function (result) {
            if (result.Success === true) {
                $('#DislikeItem-' + ItemId).html(result.Html);
            }
        },

    });

})

//ThumbClick
$(document).on('click', '.thumb ul li a', function () {

    event.preventDefault();

    var url = $(this).attr('data-image');
    var original = $(this).attr('data-original');

    $.ajax({
        beforeSend: function () {
            $('#main-image').attr('src', '/Media/loader.gif');
        },
        success: function () {
            $('#main-image').attr('src', url);
            $('#main-image').attr('xoriginal', original);
        }
    });

})

$(document).on('click', '#main-image', function () {

})

$(".Employeelink").click(function () {
    $('html, body').animate({
        scrollTop: $("#emp").offset().top
    }, 'slow');
});
//Reload Captcha

$('.reloadCaptcha').click(function () {

    $.ajax({
        url: "/Home/ReloadCaptcha",
        type: "post",
        datatype: 'json',
        success: function (result) {

            if (result !== null) {
                alert(result)
                $('#Captcha').html('<img src="' + result + '" />');
            }
        },
        error: function () {

        },
    })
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

        document.getElementById(a).value = year + "/" + month + "/" + day;

    }
}

function LoadTinymce(a) {
    tinymce.init({
        selector: a, theme: "modern", width: 1000, height: 300,
        plugins: [
                "advlist autolink link image lists charmap print preview hr anchor pagebreak",
                "searchreplace wordcount visualblocks visualchars insertdatetime media nonbreaking",
                "table contextmenu directionality emoticons paste textcolor responsivefilemanager"
        ],
        toolbar1: "undo redo | bold italic underline | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | styleselect",
        toolbar2: "| responsivefilemanager | link unlink anchor | image media | forecolor backcolor  | print preview code ",
        image_advtab: true,

        external_filemanager_path: "/filemanager/",
        external_plugins: { "filemanager": "/filemanager/plugin.min.js" },
        filemanager_title: "Responsive File Manager"
    });
}





