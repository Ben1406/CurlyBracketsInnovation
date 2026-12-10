let body = document.querySelector('body')

function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayProducts();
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
    displayProducts();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayProducts();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayProducts();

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
        displayProducts();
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
    displayProducts();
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

async function displayProducts()
{
    const tableHeader = document.getElementById("table-header");
    tableHeader.innerHTML = "";
    const tableBody = document.getElementById("table-body");
    tableBody.innerHTML = "";

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        return;
    }

    const tableHeaderRow = document.createElement("tr");
    const tableHeaderColumnId = document.createElement("th");
    tableHeaderColumnId.id = "left-text";
    tableHeaderColumnId.textContent = "Id";
    tableHeaderRow.appendChild(tableHeaderColumnId);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnAktiv = document.createElement("th");
    tableHeaderColumnAktiv.id = "center-text";
    tableHeaderColumnAktiv.textContent = "Aktiv";
    tableHeaderRow.appendChild(tableHeaderColumnAktiv);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnUdsolgt = document.createElement("th");
    tableHeaderColumnUdsolgt.id = "center-text";
    tableHeaderColumnUdsolgt.textContent = "Udsolgt";
    tableHeaderRow.appendChild(tableHeaderColumnUdsolgt);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnIkkefrigivet = document.createElement("th");
    tableHeaderColumnIkkefrigivet.id = "center-text";
    tableHeaderColumnIkkefrigivet.textContent = "Ikke Frigivet";
    tableHeaderRow.appendChild(tableHeaderColumnIkkefrigivet);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnBeskrivelse = document.createElement("th");
    tableHeaderColumnBeskrivelse.id = "left-text";
    tableHeaderColumnBeskrivelse.textContent = "Beskrivelse";
    tableHeaderRow.appendChild(tableHeaderColumnBeskrivelse);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnNormalpris = document.createElement("th");
    tableHeaderColumnNormalpris.id = "right-text";
    tableHeaderColumnNormalpris.textContent = "Normalpris";
    tableHeaderRow.appendChild(tableHeaderColumnNormalpris);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnOrdreantal = document.createElement("th");
    tableHeaderColumnOrdreantal.id = "right-text";
    tableHeaderColumnOrdreantal.textContent = "Ordre antal";
    tableHeaderRow.appendChild(tableHeaderColumnOrdreantal);
    tableHeader.appendChild(tableHeaderRow);

    const tableHeaderColumnCreate = document.createElement("th");
    tableHeaderColumnCreate.classList.add("th-button");
    const createButton = document.createElement("button");
    createButton.textContent = "OPRET NY";
    createButton.classList.add("create-button");
    createButton.onclick = () => createProduct();
    tableHeaderColumnCreate.appendChild(createButton);
    tableHeaderRow.appendChild(tableHeaderColumnCreate);
    tableHeader.appendChild(tableHeaderRow);

    await fetch(getFetchPrefix() + '/api/Products/GetAllProducts/Alle')
    .then(res => { return res.json(); })
    .then(data => data.slice().reverse().forEach(data => {
        const tableBodyRow = document.createElement("tr");

        const tableBodyColumnId = document.createElement("td");
        tableBodyColumnId.id = "left-text";
        tableBodyColumnId.textContent = data.id;
        tableBodyRow.appendChild(tableBodyColumnId);

        const tableBodyColumnAktiv = document.createElement("td");
        tableBodyColumnAktiv.id = "center-text";
        tableBodyColumnAktiv.textContent = data.aktiv == true ? "X" : "";
        tableBodyRow.appendChild(tableBodyColumnAktiv);

        const tableBodyColumnUdsolgt = document.createElement("td");
        tableBodyColumnUdsolgt.id = "center-text";
        tableBodyColumnUdsolgt.textContent = data.udsolgt == true ? "X" : "";
        tableBodyRow.appendChild(tableBodyColumnUdsolgt);

        const tableBodyColumnIkkefrigivet = document.createElement("td");
        tableBodyColumnIkkefrigivet.id = "center-text";
        tableBodyColumnIkkefrigivet.textContent = data.ikkefrigivet == true ? "X" : "";
        tableBodyRow.appendChild(tableBodyColumnIkkefrigivet);

        const tableBodyColumnBeskrivelse = document.createElement("td");
        tableBodyColumnBeskrivelse.id = "left-text";
        tableBodyColumnBeskrivelse.textContent = data.beskrivelse;
        tableBodyRow.appendChild(tableBodyColumnBeskrivelse);

        const tableBodyColumnNormalpris = document.createElement("td");
        tableBodyColumnNormalpris.id = "right-text";
        tableBodyColumnNormalpris.textContent = data.normalprisperstyk;
        tableBodyRow.appendChild(tableBodyColumnNormalpris);

        const tableBodyColumnOrdreantal = document.createElement("td");
        tableBodyColumnOrdreantal.id = "right-text";
        tableBodyColumnOrdreantal.textContent = data.ordreantal > 0 ? data.ordreantal : null;
        tableBodyRow.appendChild(tableBodyColumnOrdreantal);

        const tableBodyColumnEdit = document.createElement("td");
        const editButton = document.createElement("button");
        editButton.textContent = "Ret";
        editButton.classList.add("edit-button");
        editButton.onclick = () => editProduct(data.id);
        tableBodyColumnEdit.appendChild(editButton);
        const copyButton = document.createElement("button");
        copyButton.textContent = "Kopi";
        copyButton.classList.add("copy-button");
        copyButton.onclick = () => copyProduct(data.id);
        tableBodyColumnEdit.appendChild(copyButton);
        const deleteButton = document.createElement("button");
        deleteButton.textContent = "Slet";
        deleteButton.classList.add("delete-button");
        deleteButton.onclick = () => deleteProduct(data.id);
        tableBodyColumnEdit.appendChild(deleteButton);
        tableBodyRow.appendChild(tableBodyColumnEdit);

        tableBody.appendChild(tableBodyRow);
    }))
    .catch(error => console.log(error));
}

function editProduct(productId)
{
    window.location.href = "produkt.html?mode=edit&id=" + productId;
}

function copyProduct(productId)
{
    window.location.href = "produkt.html?mode=copy&id=" + productId;
}

async function deleteProduct(productId)
{
    if (!confirm("Er du sikker på, at du vil slette produktet?")) return;

    const response = await fetch(getFetchPrefix() + '/api/Products/DeleteProductById?id=' + productId, {
        method: "DELETE"
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }

    displayProducts();
}

function createProduct()
{
    window.location.href = "produkt.html?mode=create";
}
