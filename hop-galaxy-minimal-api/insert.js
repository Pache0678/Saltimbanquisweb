const data = [
  { name: "Grupo Escolar", category: "excursion", who: "Mínimo 20 alumnos", price: 7, unit: "€/niño", note: "Monitor incluido", isFeatured: false, featuredTag: "" },
  { name: "Grupo Premium", category: "excursion", who: "Mínimo 30 personas", price: 9, unit: "€/pers.", note: "Monitor + Snack", isFeatured: true, featuredTag: "Destacado" },
  { name: "Alquiler Evento Privado", category: "excursion", who: "Parque en exclusiva", price: 290, unit: "€ (Desde)", note: "Consultar disponibilidad", isFeatured: true, featuredTag: "Exclusivo" }
];

async function insert() {
  for (const item of data) {
    const res = await fetch("http://localhost:5050/api/admin/tarifas", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(item)
    });
    console.log(await res.text());
  }
}
insert();
