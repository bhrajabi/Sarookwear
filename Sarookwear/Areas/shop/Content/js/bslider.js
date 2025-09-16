$.fn.bSlider = function (options) {
    var settings = $.extend({
        speed: 7000,
        autoplay: true,
        arrySlider: [],
        thumbs: [],
        start: 0,
        stopHover: true,
        interval: null,
        efect: 'linear',
        dote: true,
        arrow: true,
        onMouseOver: function () { },
    }, options);

    return this.each(function () {
        var elem = this;
        $(elem).addClass('main-slider-root');
        settings.arrySlider = [];
        settings.thumbs = [];

        $(elem).children().each(function (index) {
            var classn = "";
            if (settings.arrySlider.length < 1) {
                classn = "active";
                $(this).addClass("active");
            }
            else {
                $(this).css('display', 'none');
            }
            settings.arrySlider.push($(this));
            $(this).addClass('main-slider-item');
            settings.thumbs.push('<a href="javascript:;" data-id="' + index + '" id="thumb-' + index + '" class="' + classn + '"></a>');
        })
        $(elem).removeClass('d-none');
        if (settings.dote)
            $(elem).append('<li class="main-slider-thumb">' + settings.thumbs.join('') + ' </li>');

        if (settings.arrow) {
            $(elem).append('<li class="button-next"></li>');
            $(elem).append('<li class="button-prev"></li>');
        }
        if (settings.arrySlider.length > 1)
            startInterval();

        function startInterval() {
            if (settings.autoplay)
                settings.interval = setInterval(function () {
                    if (settings.stopHover) {
                        checkIndex();
                        showSlider(settings.arrySlider[settings.start]);
                    }
                }, settings.speed);
        }
        function showSlider(x) {
            $(elem).find('.main-slider-thumb *').removeClass("active");
            $(elem).find('.main-slider-item').removeClass("active");
            $(elem).find('.main-slider-item').css('display', 'none');

            $(elem).find(x).fadeIn(800, 'swing');

            $(elem).find(x).addClass("active");
            $(elem).find('.main-slider-thumb #thumb-' + $(elem).find(x).index()).addClass("active");
        }
        function checkIndex() {
            if (settings.start >= (settings.arrySlider.length - 1)) {
                settings.start = 0;
            }
            else {
                settings.start++;
            }
        }
        $(elem).on('click', 'li.main-slider-thumb a', function (e) {
            settings.start = $(e.target).attr('data-id');
            clearInterval(settings.interval);
            showSlider(settings.arrySlider[settings.start]);
            startInterval();
        });

        $(elem).on('click', '.button-prev', function (e) {
            clearInterval(settings.interval);

            if (settings.start >= (settings.arrySlider.length - 1)) {
                settings.start = 0;
            }
            else {
                settings.start++;
            }
            showSlider(settings.arrySlider[settings.start]);
            startInterval();
        });

        $(elem).on('click', '.button-next', function (e) {
            clearInterval(settings.interval);

            if (settings.start <= 0) {
                settings.start = (settings.arrySlider.length - 1);
            }
            else {
                settings.start--;
            }
            showSlider(settings.arrySlider[settings.start]);
            startInterval();
        });

        $(elem).on('mouseover', function () {
            settings.stopHover = false;
        })

        $(elem).on('mouseout', function () {
            settings.stopHover = true;
        })
    });
}
$.fn.wSlider = function (options) {
    var settings = $.extend({
        speed: 5000,
        autoplay: true,
        arrySlider: [],
        stopHover: true,
        interval: null,
        start: 0,
    }, options);

    return this.each(function () {
        var elem = this;
        $(elem).addClass('w-slide-container');
        $(elem).prepend('<div class="content"></div>')
        $(elem).find('ul.w-slide-link-container').addClass('w-slide-link');

        $(elem).find('ul.w-slide-link').children().each(function (index) {
            $(this).addClass("w-slide-link-item");
            $(this).find('div').attr('id', 'link-' + index);
            $(this).find('div').addClass('w-slide-content');

            if (settings.arrySlider.length < 1) {
                classn = "active";
                $(this).addClass("active");
                $(elem).find('.content').html($(this).find('div').clone());
            }
            $(this).attr('data-id', index);
            settings.arrySlider.push($(this));
        })
        $(elem).removeClass('d-none');
        startInterval();
        function startInterval() {
            if (settings.autoplay)
                settings.interval = setInterval(function () {
                    if (settings.stopHover) {
                        checkIndex();
                        showSlider(settings.arrySlider[settings.start]);
                    }
                }, settings.speed);
        }
        function checkIndex() {
            if (settings.start >= (settings.arrySlider.length - 1)) {
                settings.start = 0;
            }
            else {
                settings.start++;
            }
        }
        function showSlider(x) {
            $(elem).find('*').removeClass("active");
            $(elem).find(x).fadeIn(300, 'linear');
            $(elem).find(x).addClass("active");
            $(elem).find('.content').css('display', 'none');
            $(elem).find('.content').html($(elem).find(x).find('div').clone());
            $(elem).find('.content').fadeIn(600,'swing');
        }

        $(elem).on('click', 'li.w-slide-link-item a', function (e) {
            settings.start = $(e.target).parent().attr('data-id');
            clearInterval(settings.interval);
            showSlider(settings.arrySlider[settings.start]);
            startInterval();
        });

    })
}