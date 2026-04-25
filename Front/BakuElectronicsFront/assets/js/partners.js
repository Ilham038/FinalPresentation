"use strict";

document.addEventListener("DOMContentLoaded", function () {
    var partnerModal = document.getElementById('partnerModal');

    if (partnerModal) {
        partnerModal.addEventListener('show.bs.modal', function (event) {
            var button = event.relatedTarget;
            var logoSrc = button.getAttribute('data-logo');
            var title = button.getAttribute('data-title');
            var desc = button.getAttribute('data-desc');    
            var details = button.getAttribute('data-details');
            var modalLogo = partnerModal.querySelector('#modalPartnerLogo');
            var modalTitle = partnerModal.querySelector('#modalPartnerTitle');
            var modalDesc = partnerModal.querySelector('#modalPartnerDesc');
            var modalDetails = partnerModal.querySelector('#modalPartnerDetails');
            modalLogo.src = logoSrc;
            modalTitle.textContent = title;
            modalDesc.textContent = desc;
            modalDetails.textContent = details;
        });
    }
});