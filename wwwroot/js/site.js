/* ============================================================
   SamTracks – site.js
   ============================================================ */

(function () {
  'use strict';

  /* ── Navbar scroll shadow ────────────────────────────────── */
  const navbar = document.querySelector('.navbar-custom');
  if (navbar) {
    const onScroll = () => {
      navbar.classList.toggle('scrolled', window.scrollY > 20);
    };
    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();
  }

  /* ── Animate-on-scroll via IntersectionObserver ──────────── */
  const fadeEls = document.querySelectorAll('.animate-fade-up');
  if ('IntersectionObserver' in window && fadeEls.length) {
    const observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.style.animationPlayState = 'running';
            observer.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.12 }
    );

    fadeEls.forEach((el) => {
      // Pause animation until element enters viewport
      el.style.animationPlayState = 'paused';
      observer.observe(el);
    });
  }

  /* ── Modal backdrop blur ──────────────────────────────────── */
  document.addEventListener('shown.bs.modal', () => {
    document.body.classList.add('modal-open-blur');
  });
  document.addEventListener('hidden.bs.modal', () => {
    document.body.classList.remove('modal-open-blur');
  });

  /* ── Auto-dismiss alerts after 5s ────────────────────────── */
  document.querySelectorAll('.alert.alert-success, .alert.alert-danger').forEach((alert) => {
    setTimeout(() => {
      const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
      if (bsAlert) bsAlert.close();
    }, 5000);
  });

})();
