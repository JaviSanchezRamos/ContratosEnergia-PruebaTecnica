using Microsoft.AspNetCore.Mvc;
using ContratosEnergia.Models;

namespace ContratosEnergia.Controllers
{
    public class ContratosController : Controller
    {
        private static List<Contrato> contratos = new List<Contrato>
        {
            new Contrato { Id = 1, NombreCliente = "Bon Preu", TipoCliente = "Empresa", PotenciaKW = 50.00m, FechaInicio = new DateTime(2023, 1, 10) },
            new Contrato { Id = 2, NombreCliente = "Antonio Martínez", TipoCliente = "Particular", PotenciaKW = 4.60m, FechaInicio = new DateTime(2023, 2, 15) },
            new Contrato { Id = 3, NombreCliente = "Metalúrgicas SA", TipoCliente = "Empresa", PotenciaKW = 120.00m, FechaInicio = new DateTime(2023, 3, 1) },
            new Contrato { Id = 4, NombreCliente = "Laura Fernández", TipoCliente = "Particular", PotenciaKW = 5.50m, FechaInicio = new DateTime(2023, 4, 20) },
            new Contrato { Id = 5, NombreCliente = "Mercadona", TipoCliente = "Empresa", PotenciaKW = 75.00m, FechaInicio = new DateTime(2023, 5, 10) },
            new Contrato { Id = 6, NombreCliente = "Carlos Ruiz", TipoCliente = "Particular", PotenciaKW = 3.30m, FechaInicio = new DateTime(2023, 6, 5) },
            new Contrato { Id = 7, NombreCliente = "IKEA", TipoCliente = "Empresa", PotenciaKW = 200.00m, FechaInicio = new DateTime(2023, 7, 1) },
            new Contrato { Id = 8, NombreCliente = "María López", TipoCliente = "Particular", PotenciaKW = 4.40m, FechaInicio = new DateTime(2023, 8, 12) },
            new Contrato { Id = 9, NombreCliente = "Lidl", TipoCliente = "Empresa", PotenciaKW = 80.00m, FechaInicio = new DateTime(2023, 9, 15) },
            new Contrato { Id = 10, NombreCliente = "David García", TipoCliente = "Particular", PotenciaKW = 5.75m, FechaInicio = new DateTime(2023, 10, 3) },
            new Contrato { Id = 11, NombreCliente = "Decathlon", TipoCliente = "Empresa", PotenciaKW = 95.00m, FechaInicio = new DateTime(2023, 10, 18) },
            new Contrato { Id = 12, NombreCliente = "Ana Pérez", TipoCliente = "Particular", PotenciaKW = 4.20m, FechaInicio = new DateTime(2023, 11, 2) },
            new Contrato { Id = 13, NombreCliente = "Amazon Logistics", TipoCliente = "Empresa", PotenciaKW = 180.00m, FechaInicio = new DateTime(2023, 11, 20) },
            new Contrato { Id = 14, NombreCliente = "Jordi Puig", TipoCliente = "Particular", PotenciaKW = 6.90m, FechaInicio = new DateTime(2023, 12, 1) },
            new Contrato { Id = 15, NombreCliente = "Caprabo", TipoCliente = "Empresa", PotenciaKW = 65.00m, FechaInicio = new DateTime(2023, 12, 15) }
        };

        public IActionResult Index()
        {
            return View(contratos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Contrato contrato)
        {
            if (!ValidarContrato(contrato))
            {
                return View(contrato);
            }

            contrato.Id = contratos.Max(c => c.Id) + 1;

            contratos.Add(contrato);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var contrato = contratos.FirstOrDefault(c => c.Id == id);

            if (contrato != null)
            {
                contratos.Remove(contrato);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var contrato = contratos.FirstOrDefault(c => c.Id == id);

            if (contrato == null)
            {
                return NotFound();
            }

            return View(contrato);
        }

        [HttpPost]
        public IActionResult Edit(Contrato contratoEditado)
        {
            
            if (!ValidarContrato(contratoEditado))
            {
                return View(contratoEditado);
            }

            var contrato = contratos.FirstOrDefault(c => c.Id == contratoEditado.Id);

            if (contrato == null)
            {
                return NotFound();
            }

            contrato.NombreCliente = contratoEditado.NombreCliente;
            contrato.TipoCliente = contratoEditado.TipoCliente;
            contrato.PotenciaKW = contratoEditado.PotenciaKW;
            contrato.FechaInicio = contratoEditado.FechaInicio;

            return RedirectToAction("Index");
        }

        private bool ValidarContrato(Contrato contrato)
        {
            if (string.IsNullOrWhiteSpace(contrato.NombreCliente))
            {
                ModelState.AddModelError("", "El nombre del cliente es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(contrato.TipoCliente))
            {
                ModelState.AddModelError("", "Debe seleccionar un tipo de cliente.");
            }

            if (contrato.PotenciaKW <= 0)
            {
                ModelState.AddModelError("", "La potencia debe ser mayor que 0.");
            }

            if (contrato.FechaInicio == default)
            {
                ModelState.AddModelError("", "La fecha de inicio es obligatoria.");
            }

            return ModelState.IsValid;
        }
    }
}