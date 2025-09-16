var accountApi = {
    requestCode: (data) => api.call('/account/request-verify-code', data),
    verifyCode: (data) => api.call('/account/verify-code', data),
    login: (data) => api.call('/account/login', data),
    updateProfile: (data) => api.call('/account/update-profile', data),
}