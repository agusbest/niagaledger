const format = new Intl.NumberFormat("id-ID", { maximumFractionDigits: 2 });
const value = (row, selector) => Number(row.querySelector(selector)?.value || 0);

// Invoice and journal forms: add and remove lines, and show running totals
document.querySelectorAll("[data-lines-form]").forEach((form) => {
  const body = form.querySelector("[data-lines]");
  const template = form.querySelector("[data-line-template]");
  const balance = form.querySelector("[data-balance]");
  let next = body.children.length;

  function show(name, total) {
    const cell = form.querySelector(`[data-total="${name}"]`);
    if (cell) cell.textContent = format.format(total);
  }

  function update() {
    const totals = { amount: 0, debit: 0, credit: 0 };

    body.querySelectorAll("[data-line]").forEach((row) => {
      const amount = value(row, "[data-quantity]") * value(row, "[data-price-input]");
      const cell = row.querySelector("[data-amount]");
      if (cell) cell.textContent = format.format(amount);

      totals.amount += amount;
      totals.debit += value(row, "[data-debit]");
      totals.credit += value(row, "[data-credit]");
    });

    Object.entries(totals).forEach(([name, total]) => show(name, total));

    if (balance) {
      const difference = Math.abs(totals.debit - totals.credit);
      const balanced = difference < 0.005;
      balance.textContent = balanced
        ? "Debit dan kredit harus sama."
        : `Belum seimbang, selisih ${format.format(difference)}.`;
      balance.classList.toggle("text-danger", !balanced);
    }
  }

  form.addEventListener("input", update);

  form.addEventListener("change", (event) => {
    if (!event.target.matches("[data-product]")) return;
    const price = event.target.selectedOptions[0].dataset.price;
    if (Number(price) > 0) {
      event.target.closest("[data-line]").querySelector("[data-price-input]").value = price;
    }
    update();
  });

  form.addEventListener("click", (event) => {
    if (event.target.matches("[data-add-line]")) {
      body.insertAdjacentHTML("beforeend", template.innerHTML.replaceAll("__i__", next++));
    } else if (event.target.matches("[data-remove-line]") && body.children.length > 1) {
      event.target.closest("[data-line]").remove();
    }
    update();
  });

  update();
});

// Prevents double clicks. The API also ignores a request_id that it has already posted.
document.querySelectorAll("[data-submit-once]").forEach((form) =>
  form.addEventListener("submit", () => {
    form.querySelector("button:not([type=button])").disabled = true;
  }),
);
window.addEventListener("pageshow", () =>
  document.querySelectorAll("[data-submit-once] button").forEach((b) => (b.disabled = false)),
);

document.querySelector("[data-print]")?.addEventListener("click", () => window.print());

// The menu is open in the HTML, so it works without JavaScript. Small screens start closed.
if (window.matchMedia("(max-width: 800px)").matches) {
  document.querySelector(".menu")?.removeAttribute("open");
}
