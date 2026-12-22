// Aperçu d'une photo avant l'envoi du formulaire.
// Fonctionne pour tout <input type="file" data-apercu="idDeLImage">
document.addEventListener('change', function (evenement) {
    const champ = evenement.target;
    if (!champ.matches('input[type="file"][data-apercu]')) return;

    const image = document.getElementById(champ.dataset.apercu);
    const fichier = champ.files[0];

    if (image && fichier) {
        image.src = URL.createObjectURL(fichier);
    }
});