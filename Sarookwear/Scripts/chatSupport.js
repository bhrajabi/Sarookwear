
$(function () { //This section will run whenever we call Chat.cshtml page
    $('<audio id="chatAudio"><source src="/Areas/shop/Content/noti/1.ogg" type="audio/ogg"></audio>').appendTo('body');

    $("#divChat").hide();
    $("#divLogin").show();

    var objHub = $.connection.myHub;

    loadClientMethods(objHub);

    $.connection.hub.start().done(function () {

        loadEvents(objHub);

    });

});


function loadEvents(objHub) {

    $("#btnLogin").click(function () {

        var name = $("#txtUserName").val();

        if (name.length > 0) {
            // <<<<<-- ***** Return to Server [  Connect  ] *****
            objHub.server.connect(name);

        }
        else {
            alert("Please Insert UserName and Password");
        }

    });


    $('#btnSendMessage').click(function () {

        var msg = $("#txtMessage").val();

        if (msg.length > 0) {

            var userName = $('#hUserName').val();
            // <<<<<-- ***** Return to Server [  SendMessageToGroup  ] *****
            objHub.server.sendMessageToGroup(userName, msg);

        }
    });


    $("#txtPassword").keypress(function (e) {
        if (e.which == 13) {
            $("#btnLogin").click();
        }
    });

    $("#txtMessage").keypress(function (e) {
        if (e.which == 13) {
            $('#btnSendMessage').click();
        }
    });


}

function loadClientMethods(objHub) {

    objHub.client.NoExistAdmin = function () {
        var divNoExist = $('<div><p>با عرض پوزش در حال حاظر هیچ اپراتوری آنلاین نیست</P></div>');
        $("#divChat").hide();
        $("#divLogin").show();

        $(divNoExist).hide();
        $('#divalarm').prepend(divNoExist);
        $(divNoExist).fadeIn(900).delay(9000).fadeOut(900);
    }

    objHub.client.getMessages = function (userName, message, classname,time) {

        var usericon = '';
        if (classname === "0") {
            classname = "even";
            usericon = '<i class="icofont-user-alt-3"></i>';
        }
        else {
            usericon = '<i class="icofont-headphone-alt-2"></i>';
            classname = "odd"
        }
        $("#txtMessage").val('');
        $('#divMessage').append('<div class="' + classname + '">' + usericon+'<p><span>' + time +'</span>' + message + '</p></div>');

        $("#divMessage").animate({ scrollTop: $("#divMessage")[0].scrollHeight }, 1000);

        $('#chatAudio')[0].play();
    }

    objHub.client.onConnected = function (id, userName, UserID, userGroup) {

        var strWelcome = 'Welcome' + +userName;



        $('#welcome').append('<div><p>خوش آمدید:' + userName + '</p></div>');

        $('#hId').val(id);
        $('#hUserId').val(UserID);
        $('#hUserName').val(userName);
        $('#hGroup').val(userGroup);

        $("#divChat").show();
        $("#divLogin").hide();


    }


}