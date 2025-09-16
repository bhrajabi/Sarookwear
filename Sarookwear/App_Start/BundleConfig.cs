using System.Web;
using System.Web.Optimization;

namespace Sarookwear
{
    public class BundleConfig
    {

        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/scripts").Include(

                "~/Content/assets/js/scripts.min.js"
                ));

            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-3.4.1.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.rtl.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/onlyjquery").Include(
                "~/Scripts/jquery-{version}.js"
             ));

            bundles.Add(new ScriptBundle("~/bundles/slick").Include(
                 "~/slick/slick.js"
            ));

            bundles.Add(new ScriptBundle("~/bundles/slider").Include(
                "~/Content/light-gallery/lightslider.js",
                "~/Content/light-gallery/slider.min.js"
            ));

            bundles.Add(new ScriptBundle("~/bundles/parallex").Include(
                "~/Parallex/js/jquery.cslider.min.js",
                "~/Parallex/js/modernizr.custom.28468.min.js"
                       ));

            bundles.Add(new StyleBundle("~/Content/cssrtl").Include(

                        "~/Content/assets/css/cssrtl.css"
                     ));

            #region Mobile

            bundles.Add(new StyleBundle("~/Styles/mobile").Include(
                       "~/Areas/Mobile/Content/css/bootstrap.rtl.min.css",
                       "~/Areas/Shop/Content/css/w3.css",
                       "~/Areas/Mobile/Content/css/style.css",
                       "~/Areas/shop/Content/light-gallery/lightslider.min.css",
                       "~/Areas/shop/Content/plugin/toaster/toastr.min.css"
                     ));

            bundles.Add(new ScriptBundle("~/bundles/mobile").Include(

                       "~/Areas/Mobile/Content/js/api/api.js",
                       "~/Areas/Mobile/Content/js/api/account-api.js",
                       "~/Areas/Mobile/Content/js/api/captcha-api.js",
                       "~/Areas/Mobile/Content/js/api/cart-api.js",
                       "~/Areas/Mobile/Content/js/notify.js",

                       "~/Areas/Mobile/Content/js/main.js",
                       "~/Areas/shop/Content/light-gallery/lightslider.js",
                       "~/Areas/shop/Content/plugin/toaster/toastr.min.js",
                       "~/Areas/Shop/Content/js/public.js"
                ));

            #endregion

            #region MyRegion
            bundles.Add(new StyleBundle("~/Content/cssltr").Include(
                      "~/Content/bootstrap.ltr.css",
                      "~/Content/assets/css/style.css",
                      "~/Content/Siteltr.css",
                      "~/Content/assets/css/jquery-ui-1.10.2.custom.min.css",
                      "~/Content/jquery-ui.css",
                      "~/Content/jquery.range.css",
                      "~/Scripts/PersianDateTimePicker/pwt-datepicker.css",
                      "~/slick/slick-theme.ltr.css",
                      "~/slick/slick.ltr.css",
                      "~/Content/video-js.css",
                      "~/Content/ProductsStyleltr.css",
                      "~/Content/w3.css",
                      "~/Content/mnultr.css",
                      "~/Content/media.css",
                     "~/Content/font-awesome.css",
                      "~/Content/ionicons.min.css"

                     ));

            /****************app******************/
            bundles.Add(new StyleBundle("~/appStyle").Include(
                    "~/Areas/app/assets/css/bootstrap.min.css",
                    "~/Areas/app/assets/css/bootstrap.rtl.css",
                    "~/Areas/app/assets/css/fontawesome-pro.css",
                    "~/Areas/app/assets/css/style.css",
                    "~/Areas/app/assets/css/media.css",
                    "~/Areas/app/assets/css/slick.css",
                    "~/Areas/app/assets/css/slick-theme.css"
                ));
            // Scripts
            bundles.Add(new ScriptBundle("~/appJs").Include(
                    "~/Areas/app/assets/js/jquery-3.0.0.min.js",
                    "~/Areas/app/assets/js/public.js",
                    "~/Areas/app/assets/js/slick.js"
                ));

            // Scripts Admin
            bundles.Add(new ScriptBundle("~/bundles/").Include(
                    "~/Areas/cpanel/Content/js/jquery-1.11.0.js",
                    "~/Areas/cpanel/Content/js/bootstrap.min.js",
                    "~/Areas/cpanel/Content/js/metisMenu/metisMenu.min.js",
                    "~/Areas/cpanel/Content/js/raphael/raphael.min.js",
                    "~/Areas/cpanel/Content/js/morris/morris.min.js",
                    "~/Areas/cpanel/Content/js/sb-admin-2.js",
                    "~/Areas/cpanel/Content/js/JsBarcode.all.min.js",
                    "~/Areas/cpanel/Content/js/admin-paging.js",
                    "~/Areas/cpanel/Content/js/jquery-ui.js",
                    "~/Areas/cpanel/Content/js/bootstrap-touchspain/jquery.bootstrap-touchspin.js",
                    "~/Areas/cpanel/Content/js/TagsInput/bootstrap-tagsinput.min.js",
                    "~/Areas/cpanel/Content/js/persian-date/persian-date.js",
                    "~/Areas/cpanel/Content/js/persian-date/persian-datepicker.js",
                    "~/Areas/cpanel/Content/js/persian-date/jalali.js",
                    "~/Areas/cpanel/Content/js/admin.common.js",
                    "~/Areas/cpanel/Content/js/popupWindow.js",
                    "~/Areas/cpanel/Content/js/ssi-modal/js/ssi-modal.js",
                    "~/Areas/shop/Content/js/Stracture.js",
                    "~/Areas/cpanel/Content/js/canvasjs.min.js"

                ));

            // Styles
            /////////////////////////////////////////////////////////////
            bundles.Add(new StyleBundle("~/Styles/").Include(
                    //"~/Areas/cpanel/Content/css/rtl/bootstrap.min.css",
                    //"~/Areas/cpanel/Content/css/rtl/bootstrap.rtl.css",
                    "~/Areas/shop/Content/css/bootstrap.min.css",
                    "~/Areas/cpanel/Content/css/plugins/metisMenu/metisMenu.min.css",
                    "~/Areas/cpanel/Content/css/plugins/timeline.css",
                    "~/Areas/cpanel/Content/css/rtl/sb-admin-2.css",
                    "~/Areas/cpanel/Content/css/plugins/morris.css",
                    "~/Areas/cpanel/Content/css/rtl/fontawesome-pro.min.css",
                    "~/Areas/cpanel/Content/css/rtl/jquery-ui.css",
                    "~/Areas/cpanel/Content/css/rtl/custom.css",
                    "~/Areas/cpanel/Content/css/rtl/font-awesome.min.css",
                    "~/Areas/cpanel/Content/css/rtl/jquery.bootstrap-touchspin.css",
                    "~/Areas/cpanel/Content/css/rtl/bootstrap-tagsinput.css",
                    "~/Areas/cpanel/Content/css/rtl/persian-datepicker.css",
                    "~/Areas/cpanel/Content/css/rtl/ssi-modal.css",
                    "~/Areas/cpanel/Content/css/rtl/colors.min.css",
                    "~/Areas/cpanel/Content/css/rtl/media.css",
                    "~/Areas/cpanel/Content/css/rtl/public.css",
                   "~/Areas/cpanel/Content/css/rtl/icofont.min.css"

                ));
            #endregion

            #region shop
            bundles.Add(new StyleBundle("~/Styles/sarook").Include(
                "~/Areas/shop/Content/css/style.css",
                "~/Areas/shop/Content/css/bootstrap.min.css",
                "~/Areas/shop/Content/css/flexslider.css",
                "~/Areas/shop/Content/css/fontawesome-pro.min.css",
                "~/Areas/shop/Content/css/menub.css",
                "~/Areas/shop/Content/css/bSlider.css",
                "~/Areas/shop/Content/light-gallery/lightslider.min.css",
                "~/Areas/shop/Content/plugin/starRating/src/css/star-rating-svg.css",
                "~/Areas/shop/Content/plugin/toaster/toastr.min.css",
                "~/Areas/shop/Content/slick/slick.css",
                "~/Areas/shop/Content/slick/slick-theme.css",
                "~/Areas/shop/Content/slick/lazy-load-slick.css",
                "~/Areas/shop/Content/css/w3.css",
                "~/Areas/shop/Content/css/mdb.min.css",
                "~/Areas/shop/Content/css/icofont.min.css",
                "~/Areas/shop/Content/css/animate.css",
                "~/Content/site.css",
                "~/Areas/Mobile/Content/css/style.css"
               ));
            
            bundles.Add(new ScriptBundle("~/bundles/sarook").Include(
                "~/Areas/shop/Content/js/jquery-3.0.0.min.js",
                "~/Areas/shop/Content/js/bootstrap.min.js",
                "~/Areas/shop/Content/js/popper.min.js",
                "~/Areas/shop/Content/js/Stracture.js",
                "~/Areas/shop/Content/js/jquery.flexslider.js",
                "~/Areas/shop/Content/js/jquery-ui.js",
                "~/Areas/shop/Content/js/public.js",
                "~/Areas/shop/Content/js/bslider.js",
                "~/Areas/Mobile/Content/js/api/api.js",
                "~/Areas/Mobile/Content/js/api/account-api.js",
                "~/Areas/Mobile/Content/js/api/captcha-api.js",
                "~/Areas/Mobile/Content/js/api/cart-api.js",
                "~/Areas/Mobile/Content/js/notify.js",
                "~/Areas/Mobile/Content/js/main.js",
                "~/Areas/shop/Content/light-gallery/lightslider.js",
                "~/Areas/shop/Content/plugin/starRating/src/jquery.star-rating-svg.js",
                "~/Scripts/persianDatepicker.js",
                "~/Areas/shop/Content/plugin/toaster/toastr.min.js",
                "~/Areas/shop/Content/js/bootstrap-input-spinner.js",
                "~/Areas/shop/Content/slick/slick.js",
                "~/Areas/shop/Content/js/mdb.min.js"
                ));
            #endregion

            BundleTable.EnableOptimizations = true;
        }
    }
}
