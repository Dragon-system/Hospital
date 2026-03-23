using Hospital.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.Migrations
{
    /// <inheritdoc />
    public partial class IsertData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                                INSERT INTO Doctors (Name, Images, Specialization) VALUES
                                ('Dr. Ahmed Hassan', '/images/doctor1.jpg', 'Cardiology'),
                                ('Dr. Mohamed Ali', '/images/doctor2.jpg', 'Dermatology'),
                                ('Dr. Mahmoud Salah', '/images/doctor3.jpg', 'Orthopedics'),
                                ('Dr. Youssef Ibrahim', '/images/doctor4.jpg', 'Neurology'),
                                ('Dr. Omar Khaled', '/images/doctor5.jpg', 'Pediatrics'),
                                ('Dr. Mostafa Adel', '/images/doctor6.jpg', 'General Surgery')
                                ");
                                   
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"DELETE TABLE Doctors");
        }
    }
}
