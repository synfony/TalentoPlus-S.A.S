using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using TalentoAdmin.Web.Data;
using TalentoAdmin.Web.Models;
using TalentoAdmin.Web.Repositories; // Add this using statement

namespace TalentoAdmin.Web.Services
{
    public class ExcelImportService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _departmentRepository;

        public ExcelImportService(IEmployeeRepository employeeRepository, IDepartmentRepository departmentRepository)
        {
            _employeeRepository = employeeRepository;
            _departmentRepository = departmentRepository;
        }

        public async Task<List<string>> ImportData(Stream stream)
        {
            var errorLog = new List<string>();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage(stream))
            {
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null)
                {
                    errorLog.Add("El archivo Excel está vacío o corrupto.");
                    return errorLog;
                }

                // --- FASE 1: Procesar y Asegurar Departamentos ---
                // Collect all unique department names from Excel first
                var uniqueDepartmentNamesInExcel = new HashSet<string>();
                for (int rowNum = 2; rowNum <= worksheet.Dimension.End.Row; rowNum++)
                {
                    var departmentName = worksheet.Cells[rowNum, 11]?.Text?.Trim() ?? string.Empty;
                    if (!string.IsNullOrEmpty(departmentName))
                    {
                        uniqueDepartmentNamesInExcel.Add(departmentName);
                    }
                }

                // Load existing departments
                var existingDepartments = await _departmentRepository.GetAllAsync();
                var departmentsCache = existingDepartments.ToDictionary(d => d.Name, d => d);
                
                // Identify and prepare new departments
                foreach (var name in uniqueDepartmentNamesInExcel)
                {
                    if (!departmentsCache.ContainsKey(name))
                    {
                        var newDept = new Department { Name = name };
                        try
                        {
                            await _departmentRepository.AddAsync(newDept); // Add and save individually
                            departmentsCache.Add(newDept.Name, newDept); // Add to cache after saving to get ID
                        }
                        catch (Exception deptEx)
                        {
                            errorLog.Add($"Error al guardar el nuevo departamento '{name}': {deptEx.Message}");
                            // Continue processing other departments/employees if possible
                        }
                    }
                }

                // --- FASE 2: Procesar y Guardar Empleados ---
                for (int rowNum = 2; rowNum <= worksheet.Dimension.End.Row; rowNum++)
                {
                    Employee? employee = null;
                    bool isNewEmployee = false;
                    bool isValidRow = true;

                    try
                    {
                        var documentId = worksheet.Cells[rowNum, 3]?.Text?.Trim() ?? string.Empty;
                        if (string.IsNullOrEmpty(documentId))
                        {
                            errorLog.Add($"Fila {rowNum}: DocumentId no puede estar vacío. Empleado omitido.");
                            isValidRow = false;
                            continue;
                        }

                        employee = await _employeeRepository.GetByDocumentIdAsync(documentId);

                        isNewEmployee = (employee == null);
                        if (isNewEmployee)
                        {
                            employee = new Employee { DocumentId = documentId };
                        }

                        // Parse data from Excel columns
                        employee!.FirstName = worksheet.Cells[rowNum, 1]?.Text?.Trim() ?? string.Empty; // Added '!'
                        employee.LastName = worksheet.Cells[rowNum, 2]?.Text?.Trim() ?? string.Empty;
                        employee.Address = worksheet.Cells[rowNum, 4]?.Text?.Trim() ?? string.Empty;
                        employee.PhoneNumber = worksheet.Cells[rowNum, 5]?.Text?.Trim() ?? string.Empty;

                        if (decimal.TryParse(worksheet.Cells[rowNum, 6]?.Text, out decimal salary))
                        {
                            employee.Salary = salary;
                        }
                        else
                        {
                            errorLog.Add($"Fila {rowNum}: Salario inválido '{worksheet.Cells[rowNum, 6]?.Text}'. Se usará 0.");
                            employee.Salary = 0;
                        }

                        if (DateTime.TryParse(worksheet.Cells[rowNum, 7]?.Text, out DateTime hireDate))
                        {
                            employee.HireDate = hireDate;
                        }
                        else
                        {
                            errorLog.Add($"Fila {rowNum}: Fecha de Contratación inválida '{worksheet.Cells[rowNum, 7]?.Text}'. Se usará la fecha actual.");
                            employee.HireDate = DateTime.UtcNow;
                        }

                        employee.Status = worksheet.Cells[rowNum, 8]?.Text?.Trim() ?? string.Empty;
                        employee.EducationLevel = worksheet.Cells[rowNum, 9]?.Text?.Trim() ?? string.Empty;
                        employee.Profile = worksheet.Cells[rowNum, 10]?.Text?.Trim() ?? string.Empty;

                        // Handle Department using the pre-loaded/pre-saved departments
                        var departmentName = worksheet.Cells[rowNum, 11]?.Text?.Trim() ?? string.Empty;
                        if (string.IsNullOrEmpty(departmentName) || !departmentsCache.TryGetValue(departmentName, out var department))
                        {
                            errorLog.Add($"Fila {rowNum}: Departamento '{departmentName}' no encontrado o vacío para el empleado '{employee.FirstName} {employee.LastName}'. Empleado omitido.");
                            isValidRow = false;
                            continue;
                        }
                        
                        employee.DepartmentId = department.Id;

                        // If all checks pass, add or update the employee
                        if (isValidRow)
                        {
                            if (isNewEmployee)
                            {
                                await _employeeRepository.AddAsync(employee);
                            }
                            else
                            {
                                await _employeeRepository.UpdateAsync(employee);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errorLog.Add($"Fila {rowNum}: Error al procesar el empleado '{employee?.FirstName ?? "N/A"} {employee?.LastName ?? "N/A"}' - {ex.Message}");
                        isValidRow = false;
                    }
                }
            }

            return errorLog;
        }
    }
}
