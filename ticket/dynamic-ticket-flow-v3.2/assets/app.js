// Prototype: small interactions, no server calls.
(function () {
  var root = document.documentElement;
  try { var t = localStorage.getItem('hrm-theme'); if (t) root.setAttribute('data-theme', t); } catch (e) {}
  var themeBtn = document.getElementById('theme-toggle');
  if (themeBtn) themeBtn.addEventListener('click', function () {
    var cur = root.getAttribute('data-theme');
    var next = cur === 'dark' ? 'light' : 'dark';
    root.setAttribute('data-theme', next);
    try { localStorage.setItem('hrm-theme', next); } catch (e) {}
  });
  // Segmented buttons: only one button selected per group
  document.querySelectorAll('.seg').forEach(function (g) {
    g.addEventListener('click', function (ev) {
      var b = ev.target.closest('button'); if (!b) return;
      g.querySelectorAll('button').forEach(function (x) { x.setAttribute('aria-pressed', x === b ? 'true' : 'false'); });
      if (g.dataset.sim) {
        var long = b.dataset.days === '7';
        document.querySelectorAll('[data-long]').forEach(function (el) { el.hidden = !long; });
        document.querySelectorAll('[data-short]').forEach(function (el) { el.hidden = long; });
      }
    });
  });
  // Select a field in the form builder
  var cards = document.querySelectorAll('.fcard');
  var title = document.getElementById('prop-title');
  cards.forEach(function (c) {
    c.addEventListener('click', function () {
      cards.forEach(function (x) { x.setAttribute('aria-pressed', x === c ? 'true' : 'false'); });
      if (title) title.textContent = 'Properties: ' + c.dataset.name;
    });
  });
})();

/* v3: shrink the graph to fit the frame, no horizontal scrolling */
(function(){
  function fit(){document.querySelectorAll('.graph-wrap').forEach(function(w){var g=w.querySelector('.graph');if(!g)return;
    g.style.zoom=1;var s=Math.min(1,(w.clientWidth-2)/816);g.style.zoom=s;g.dataset.scale=s;});}
  window.addEventListener('resize',fit);document.addEventListener('DOMContentLoaded',fit);
  document.addEventListener('click',function(e){if(e.target.closest('[data-g]'))setTimeout(fit,0)});
  window.hrmFitGraphs=fit;
})();
