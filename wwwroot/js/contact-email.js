// This file sends the Contact form through EmailJS, like the Website-Portfolio project.
(() => {
    const form = document.getElementById("contactForm");
    if (!form) return;

    const serviceId = form.dataset.emailjsServiceId;
    const templateId = form.dataset.emailjsTemplateId;
    const publicKey = form.dataset.emailjsPublicKey;
    const status = document.getElementById("contactClientStatus");
    const button = form.querySelector("button[type='submit']");
    const buttonLabel = button?.querySelector(".btn-label");
    const originalButtonText = buttonLabel?.textContent ?? "Send message";

    // Show the result safely as plain text from either the app or EmailJS.
    function showStatus(type, message) {
        if (!status) return;

        status.hidden = false;
        status.className = `form-alert form-alert-${type}`;
        status.textContent = message;
    }

    // Restore the button after success or failure so the visitor can try again.
    function setSending(isSending) {
        if (button) button.disabled = isSending;
        if (buttonLabel) {
            buttonLabel.textContent = isSending
                ? (button.dataset.loadingText || "Sending…")
                : originalButtonText;
        }
        button?.classList.toggle("is-loading", isSending);
    }

    // EmailJS's public key is designed to be used in browser code.
    if (window.emailjs && publicKey) {
        window.emailjs.init({
            publicKey,
            limitRate: {
                id: "rebyulusyon-contact-form",
                throttle: 10000
            }
        });
    }

    form.addEventListener("submit", async (event) => {
        // The shared auth.js script has already checked all visible form fields.
        // If one is invalid, let its inline field error and focus behavior take over.
        if (form.querySelector("[aria-invalid='true']")) return;

        event.preventDefault();

        // A filled honeypot is likely a bot. Do not send its message to EmailJS.
        const honeypot = form.querySelector("[name='CompanyWebsite']");
        if (honeypot?.value.trim()) {
            form.reset();
            showStatus("success", "Your message was sent. Thank you for contacting us!");
            setSending(false);
            return;
        }

        if (!serviceId || !templateId || !publicKey) {
            showStatus("error", "Email is not configured yet. Please try again later.");
            setSending(false);
            return;
        }

        if (!window.emailjs) {
            showStatus("error", "Email service did not load. Please refresh and try again.");
            setSending(false);
            return;
        }

        setSending(true);
        if (status) status.hidden = true;

        try {
            // These variable names must match the Rebyulusyon EmailJS template.
            await window.emailjs.send(serviceId, templateId, {
                username: form.querySelector("#Username").value.trim(),
                topic: form.querySelector("#Subject").value.trim(),
                message: form.querySelector("#Message").value.trim()
            });

            form.reset();
            showStatus("success", "Your message was sent. Thank you for contacting us!");
        } catch (error) {
            console.error("EmailJS error:", error);
            showStatus(
                "error",
                error?.text || error?.message || "We could not send your message right now. Please try again later."
            );
        } finally {
            setSending(false);
        }
    });
})();
