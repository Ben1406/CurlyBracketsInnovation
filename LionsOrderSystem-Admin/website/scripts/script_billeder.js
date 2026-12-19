let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayImages();
}

function getFetchPrefix()
{
    var prefix = "";

    if (window.location.hostname == "127.0.0.1")
    {
        prefix = "https://localhost:44373";
    }
    if (window.location.hostname == "lcvinderup.dk" || window.location.hostname == "admin.lcvinderup.dk")
    {
        prefix = "https://lcvinderup.dk";
    }

    return prefix;
}

function openLogin()
{
    sessionStorage.removeItem("login");

    const modalLogin = document.getElementById("modal-login");
    const user = document.getElementById("user");
    user.value = "";
    const pass = document.getElementById("pass");
    pass.value = "";

    modalLogin.classList.add("active");
    showUsername();
    displayImages();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayImages();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayImages();

    var name = "";

    const user = document.getElementById("user");
    const pass = document.getElementById("pass");

    const bruger = {
        initialer: user.value,
        navn: "",
        mail: "",
        adgangskode: pass.value,
        ordrebesked: false
    };

    await fetch(getFetchPrefix() + '/api/Users/ValidateUser', {
        method: "POST",
        body: JSON.stringify(bruger),
        headers: {
            'Content-Type': 'application/json'
        }
    })
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        name = data.navn
    }))
    .catch(error => console.log(error));

    if (name.length == 0)
    {
        alert("Initialer eller adgangskode er forkert");
        showUsername();
        displayImages();
        return;
    }

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    login.push({
        initialer: user.value,
        navn: name
    });
    sessionStorage.setItem("login", JSON.stringify(login));

    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayImages();
}

function checkIfUserIsLoggedIn()
{
    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length > 0 && login[0].navn.length > 0)
    {
        return;
    }
 
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.add("active");
}

function showUsername()
{
    const loginButton = document.getElementById("user-login");
    const loginUser = JSON.parse(sessionStorage.getItem("login")) || [];
    if (loginUser.length > 0 && loginUser[0].navn.length > 0)
    {
        loginButton.textContent = loginUser[0].initialer;
    } else {
        loginButton.textContent = "Login";
    }
}

async function displayImages()
{
    const imageswrap = document.getElementsByClassName("images-wrap")[0];
    const imagecontainer = document.getElementsByClassName("image-container")[0];
    const newimagewrap = document.getElementsByClassName("new-image-wrap")[0];
    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        imageswrap.style.display = "none";
        imagecontainer.style.display = "none";
        newimagewrap.style.display = "none";
        return;
    }

    imageswrap.style.display = "flex";
    imagecontainer.style.display = "grid";
    newimagewrap.style.display = "flex";

    const imageContainer = document.getElementsByClassName("image-container")[0];
    imageContainer.innerHTML = "";

    await fetch(getFetchPrefix() + '/api/Files/GetListOfImageFiles')
    .then(res => { return res.json(); })
    .then(data => data.forEach(data => {
        const imageBox = document.createElement("div");
        imageBox.classList.add("image-box");
        const imageItem = document.createElement("img")
        imageItem.classList.add("image-item");
        imageItem.src = "https://lcvinderup.dk/website/images/"+ data.name;
        imageItem.alt = "venter på foto";
        imageBox.appendChild(imageItem);
        const spanItem = document.createElement("span")
        spanItem.classList.add("span-item");
        spanItem.textContent = data.name;
        imageBox.appendChild(spanItem);
        const buttonItem = document.createElement("button")
        buttonItem.classList.add("button-item");
        buttonItem.textContent = "Slet";
        buttonItem.onclick = () => deleteImage(data.name);
        imageBox.appendChild(buttonItem);
        imageContainer.appendChild(imageBox);
    }));
}

async function deleteImage(filename)
{
    if (!confirm("Er du sikker på, at du vil slette produkt billedet?")) return;

    const response = await fetch(getFetchPrefix() + '/api/Files/DeleteImageFile?filnavn=' + filename, {
        method: "DELETE"
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }

    displayImages();
}

async function createImage()
{
    const filename = "C:/Users/benny/OneDrive/Pictures/IMG_6214.jpeg";

    if (filename.length == 0) {
        alert("Ingen fil valgt.");
        return;
    }

    const formData = new FormData();
    formData.append("fil", filename);

    try {
        const response = await fetch(getFetchPrefix() + "/api/Files/UploadImage", {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            filename = "";
        } else {
            const errorText = await response.text();
            alert("Fejl ved upload: " + errorText);
        }
    } catch (error) {
        alert("Netværksfejl under upload");
        console.error(error);
    }
}

async function fileChanged()
{
    const MAX_FILE_SIZE = 10_485_760; // 10 MB (matcher din RequestSizeLimit)
    const preview = document.getElementById('preview');
    const fileInput = document.getElementById('fileInput');
    const file = fileInput.files[0];

    if (!file) {
        preview.style.display = 'none';
        return;
    }

    if (file.size > MAX_FILE_SIZE) {
        alert('Filen er for stor. Maksimal størrelse er 10 MB.');
        fileInput.value = '';
        preview.style.display = 'none';
        return;
    }

    const reader = new FileReader();
    reader.onload = (e) => {
        preview.src = e.target.result;
        preview.style.display = 'block';
    };
    reader.readAsDataURL(file);
}

async function addImage() {
    console.log("addImage");

    const form = document.getElementById('uploadForm');
    const preview = document.getElementById('preview');
    const submitBtn = document.getElementById('submitBtn');
    const fileInput = document.getElementById('fileInput');
    const file = fileInput.files[0];
    
    if (!file) {
        alert("Ingen fil valgt.");
        return;
    }

    const formData = new FormData();
    formData.append('fil', file);

    submitBtn.disabled = true;
    submitBtn.textContent = 'Uploader...';

    try
    {
        const response = await fetch(getFetchPrefix() + "/api/Files/UploadImage", {
            method: 'POST',
            body: formData
        });

        if (response.ok) {
            form.reset();
            preview.style.display = 'none';
        } else {
            const errorText = await response.text();
            alert("Fejl: " + response.status + " (" + errorText + ")");
        }
    } catch (error) {
        alert('Netværksfejl: Kunne ikke oprette forbindelse til serveren.');
        console.error(error);
    } finally {
        submitBtn.disabled = false;
        submitBtn.textContent = 'Tilføj billede';
    }

    displayImages();
}
