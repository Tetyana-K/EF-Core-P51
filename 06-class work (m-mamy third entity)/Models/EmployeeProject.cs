using Microsoft.EntityFrameworkCore;

namespace _06_class_work__m_mamy_third_entity_.Models
{
    [PrimaryKey(nameof(EmployeeId), nameof(ProjectId))] // вказали, що первинним ключем для майбутньої ьаблиці буде складений ключ на полях EmployeeId + ProjectId 
    internal class EmployeeProject // третя сутність, створюємо явно для зв'язку багато-до багато між Employee та Project
    {
        public int EmployeeId { get; set; }
        public int ProjectId { get; set; }

        public required string Role { get; set; }

        public Employee? Employee { get; set; } // нав. властивість для зв'язку з Працівником
        public Project? Project { get; set; } // нав. властивість для зв'язку з Проєктом

    }
}