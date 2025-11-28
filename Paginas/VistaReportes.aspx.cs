using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebReportes.Models;

namespace WebReportes.Paginas
{
    public partial class VistaReportes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // simulacion de datos Json
                var data = new List<Persona>
                    {
                       new Persona { Id = 1, Name = "Juan ", Age = 30 },
                       new Persona { Id = 2, Name = "Maria ", Age = 25 },
                       new Persona { Id = 3, Name = "Carlos ", Age = 28 } // Fixed missing closing brace and comma
                    };

                gvData.DataSource = data;
                gvData.DataBind();
            }
        }

        protected void btnGenerarPDF_Click(object sender, EventArgs e)
        {
            //Simulación de datos JSON
            var data = new List<Persona>
                {
                    new Persona { Id=1, Name="Jeremy", Age=26},
                    new Persona { Id=2, Name="Allen", Age=20},
                    new Persona { Id=3, Name="Bryan", Age=22}
                };

            //ruta temporal
            string ruta = Server.MapPath("~/Reportes/GeneratedReport.pdf");

            //crear un archivo pdf 
            using (var writer = new PdfWriter(ruta))
            {
                using (var pdf = new PdfDocument(writer))
                {
                    var documentop = new iText.Layout.Document(pdf);
                    documentop.Add(new Paragraph("Reporte de personas"));

                    foreach (var person in data)
                    {
                        documentop.Add(new Paragraph($"ID: {person.Id}"));
                        documentop.Add(new Paragraph($"Nombre: {person.Name}"));
                        documentop.Add(new Paragraph($"Edad: {person.Age}"));
                        documentop.Add(new Paragraph("-----------------------------------------"));
                    }

                    documentop.Close();
                }
            }
            // Descargar el archivo PDF
            Response.ContentType = "application/pdf";
            Response.AppendHeader("Content-Disposition", "attachment; filename=Reporte.pdf");
            Response.TransmitFile(ruta);
            Response.End();
        }
    }
    }
