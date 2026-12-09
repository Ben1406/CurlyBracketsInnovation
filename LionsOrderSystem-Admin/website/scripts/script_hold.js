let body = document.querySelector('body')

async function pageLoaded() {
    checkIfUserIsLoggedIn();
    showUsername();
    displayTeam();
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
    displayTeam();
}

function closeLogin()
{
    const modalLogin = document.getElementById("modal-login");
    modalLogin.classList.remove("active");
    showUsername();
    displayTeam();
}

async function userLogin()
{
    sessionStorage.removeItem("login");
    showUsername();
    displayTeam();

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
        displayTeam();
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
    displayTeam();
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

async function displayTeam()
{
    const teamForm = document.getElementById("team-form");

    const login = JSON.parse(sessionStorage.getItem("login")) || [];
    if (login.length == 0 || login[0].navn.length == 0)
    {
        teamForm.style.display = "none";
        return;
    }

    var url_string = window.location.href;
    var url = new URL(url_string);
    var paramMode = url.searchParams.get("mode");
    var paramId = url.searchParams.get("id");

    if (paramMode != "edit" && paramMode != "create")
    {
        teamForm.style.display = "none";
        return;
    }

    teamForm.style.display = "flex";

    const title1 = document.getElementById("title1");
    var titleText = "";
    if (paramMode == "edit") titleText = "RET HOLD";
    if (paramMode == "create") titleText = "OPRET NYT HOLD";
    title1.textContent = titleText;

    const teamId = document.getElementsByClassName("team-id")[0];
    const teamChauffør = document.getElementsByClassName("team-chauffør")[0];
    const teamTelefon = document.getElementsByClassName("team-telefon")[0];
    const teamLast = document.getElementsByClassName("team-last")[0];
    const teamHjælpere = document.getElementsByClassName("team-hjælpere")[0];
    const teamRuteA = document.getElementsByClassName("team-rute-a")[0];
    const teamRuteB = document.getElementsByClassName("team-rute-b")[0];
    const teamRuteC = document.getElementsByClassName("team-rute-c")[0];
    const teamRuteD = document.getElementsByClassName("team-rute-d")[0];
    const teamRuteE = document.getElementsByClassName("team-rute-e")[0];
    const teamRuteF = document.getElementsByClassName("team-rute-f")[0];

    if (paramMode == "create")
    {
        teamId.value = 0;
        teamChauffør.value = "";
        teamTelefon.value = "";
        teamLast.value = 0;
        teamHjælpere.value = "";
        teamRuteA.value = "";
        teamRuteB.value = "";
        teamRuteC.value = "";
        teamRuteD.value = "";
        teamRuteE.value = "";
        teamRuteF.value = "";
    }

    if (paramMode == "edit")
    {
        await fetch(getFetchPrefix() + '/api/Teams/GetTeamById/' + paramId)
        .then(res => { return res.json(); })
        .then(data => {
            teamId.value = data.id;
            teamId.disabled = true;

            teamChauffør.value = data.chauffør;
            teamTelefon.value = data.telefon;
            teamLast.value = data.last ?? 0;
            teamHjælpere.value = data.hjælpere;
            teamRuteA.value = data.rute_a;
            teamRuteB.value = data.rute_b;
            teamRuteC.value = data.rute_c;
            teamRuteD.value = data.rute_d;
            teamRuteE.value = data.rute_e;
            teamRuteF.value = data.rute_f;
        })
    }
}

async function saveTeam()
{
    const teamId = document.getElementsByClassName("team-id")[0];
    const teamChauffør = document.getElementsByClassName("team-chauffør")[0];
    const teamTelefon = document.getElementsByClassName("team-telefon")[0];
    const teamLast = document.getElementsByClassName("team-last")[0];
    const teamHjælpere = document.getElementsByClassName("team-hjælpere")[0];
    const teamRuteA = document.getElementsByClassName("team-rute-a")[0];
    const teamRuteB = document.getElementsByClassName("team-rute-b")[0];
    const teamRuteC = document.getElementsByClassName("team-rute-c")[0];
    const teamRuteD = document.getElementsByClassName("team-rute-d")[0];
    const teamRuteE = document.getElementsByClassName("team-rute-e")[0];
    const teamRuteF = document.getElementsByClassName("team-rute-f")[0];

    if (teamId.value.length == 0)
    {
        alert("Mangler team id");
        return;
    }

    if (teamChauffør.value.length == 0)
    {
        alert("Mangler chauffør");
        return;
    }

    const team = {
        id: teamId.value,
        chauffør: teamChauffør.value ?? "",
        telefon: teamTelefon.value ?? "",
        last: teamLast.value > 0 ? teamLast.value : null,
        hjælpere: teamHjælpere.value ?? "",
        rute_a: teamRuteA.value ?? "",
        rute_b: teamRuteB.value ?? "",
        rute_c: teamRuteC.value ?? "",
        rute_d: teamRuteD.value ?? "",
        rute_e: teamRuteE.value ?? "",
        rute_f: teamRuteF.value ?? ""
    };

    var url_string = window.location.href;
    var url = new URL(url_string);
    var paramMode = url.searchParams.get("mode");

    if (paramMode == "edit")
    {
        await postTeam(team, '/api/Teams/ModifyTeam');
    }

    if (paramMode == "create")
    {
        await postTeam(team, '/api/Teams/CreateTeam');
    }

    window.location.href = "leveringsplan.html";
}

async function postTeam(team, url)
{
    const response = await fetch(getFetchPrefix() + url, {
        method: "POST",
        body: JSON.stringify(team),
        headers: {
            'Content-Type': 'application/json'
        }
    });

    if (!response.ok)
    {
        console.log("Error: " + response.statusText);
        return;
    }
}
