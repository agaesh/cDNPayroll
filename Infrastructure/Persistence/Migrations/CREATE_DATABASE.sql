CREATE DATABASE IF NOT EXISTS `my_database` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `my_database`;

CREATE TABLE Employees (
    id INT AUTO_INCREMENT PRIMARY KEY,
    employee_no VARCHAR(50) NOT NULL UNIQUE, -- Generated field
    firstname VARCHAR(50) NOT NULL,
    lastname VARCHAR(50) NOT NULL,
    national_id VARCHAR(20) NOT NULL UNIQUE,
    contact_no VARCHAR(20),
    ResidenceAddress VARCHAR(255),
    dob DATE NOT NULL,
    WorkingDays SET('Monday','Tuesday','Wednesday','Thursday','Friday','Saturday','Sunday') 
    NOT NULL DEFAULT 'Monday,Tuesday,Wednesday,Thursday,Friday',
    SkillSets VARCHAR(50) NULL,
    daily_rate DECIMAL(10,2) DEFAULT 0.00
);

--CREATE TABLE skills (
--    id INT AUTO_INCREMENT PRIMARY KEY,
--    name VARCHAR(100) NOT NULL UNIQUE
--);

--CREATE TABLE EmployeeSkills (
--    employee_id INT,
--    skill_id INT,
--    PRIMARY KEY (employee_id, skill_id),
--    FOREIGN KEY (employee_id) REFERENCES Employees(id) ON DELETE CASCADE,
--    FOREIGN KEY (skill_id) REFERENCES skills(id) ON DELETE CASCADE
--);

--CREATE Attendance (
--    id INT AUTO_INCREMENT PRIMARY KEY,
--    employee_id INT NOT NULL,
--    date DATE NOT NULL,
--    status ENUM('Present', 'Absent', 'On Leave') NOT NULL,
--    FOREIGN KEY (employee_id) REFERENCES Employees(id) ON DELETE CASCADE
--);
