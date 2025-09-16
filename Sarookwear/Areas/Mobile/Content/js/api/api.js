var api = {
    call: (url, data) => {
        return new Promise(function (resolve, reject) {
            $.ajax({
                url: url,
                type: 'post',
                dataType: 'json',
                data: data,
                success: (result) => {
                    if (!result.IsSuccess) {
                        return reject(result.ErrorMessage);
                    }

                    resolve(result.Result);
                },
                error: (xhr) => reject(xhr.responseText)
            });
        });
    },
     captcha: (url, data) => {
        return new Promise(function (resolve, reject) {
            $.ajax({
                url: url,
                type: 'post',
                dataType: 'json',
                data: data,
                success: (result) => resolve(result),
                error: (xhr) => reject(xhr.responseText)
            });
        });
    }
};
