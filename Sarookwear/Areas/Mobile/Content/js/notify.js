var notify = {
    success: (msg, title) => toastr.success(msg, title),
    error: (msg, title) => toastr.error(msg, title),
    warning: (msg, title) => toastr.warning(msg, title)
}