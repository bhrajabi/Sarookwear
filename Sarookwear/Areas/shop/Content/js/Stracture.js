class View {
    constructor(params = null) {
        this._vision = this.createVision(params);
        this._params = params;
    }

    createVision(params) {

    }

    get params() {
        return this._params;
    }

    set params(value) {
        this._params = value;
    }

    get vision() {
        return this._vision;
    }

    set vision(value) {
        this._vision = value;
    }

    
}

function PopupChat(param) {
    let popup = new PopupChatWindow(param);
    document.body.appendChild(popup._vision);
}

class PopupChatWindow extends View {
    createVision(param) {
        let root = document.createElement("div");
        root.classList.add("popup");
        let elems = [];

        let Id = 1;

        for (var i = 0; i < document.getElementsByClassName("popup").length; i++) {
            elemId++;
        }

        let elemId = "popup-" + Id;
        root.id = elemId;

        let container = document.createElement("div");
        container.classList.add("popup-container");
        container.style.width = param[0]['width'] + "px";
        container.style.height = param[0]['height'] + "px";
        container.style.overflowY = param[0]['overflowY'];

        let header = document.createElement("div");
        header.classList.add("popup-header");

        container.appendChild(header);

        let title = document.createElement("h4");
        title.classList.add("popup-header-title");
        title.innerHTML = param[0]['title'];

        let closeBtn = document.createElement("a");
        closeBtn.classList.add("close-btn");
        closeBtn.href = "javascript:;";
        closeBtn.innerHTML = '×';
        closeBtn.addEventListener("click", function () {
            var main = document.getElementById(elemId);
            main.remove();
        });

        header.appendChild(title);
        header.appendChild(closeBtn);

        let body = document.createElement("div");
        body.classList.add("popup-body");
       // body.style.height = param[0]['height'] + "px";

        container.appendChild(body);

        body.innerHTML = param[0]['html'];

        root.appendChild(container);

        return root;
    }
}
