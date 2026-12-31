CREATE DATABASE CV;
GO
USE CV;
CREATE TABLE Candidate(CVNo INT PRIMARY KEY, FullName NVARCHAR(100) NOT NULL, EmailAddress VARCHAR(100), WorkExperienceYear INT, ExpectedSalary INT);
CREATE TABLE Skill(SkillNo INT PRIMARY KEY, SkillName NVARCHAR(100) NOT NULL);
CREATE TABLE CandidateSkill(CVNo INT REFERENCES Candidate, SkillNo INT REFERENCES Skill, PRIMARY KEY(CVNo,SkillNo));
CREATE TABLE Job(JobId INT PRIMARY KEY, JobTitle NVARCHAR(200), JobDescription NVARCHAR(500), RequiredSkillId INT REFERENCES Skill, RequiredExperience INT, RequiredMaxSalary INT);
INSERT Candidate VALUES(1,N'Nguyễn Văn A','a@gmail.com',1,4000),(2,N'Nguyễn Văn B','b@gmail.com',2,5000),(3,N'Nguyễn Văn C','c@gmail.com',5,6000),(4,N'Nguyễn Văn D','d@gmail.com',4,3000),(5,N'Nguyễn Văn E','e@gmail.com',NULL,NULL);
INSERT Skill VALUES(1,N'C#'),(2,N'Java'),(3,N'Spring Boot (Java)'),(4,N'Python'),(5,N'HTML, CSS, Javascript');
INSERT CandidateSkill VALUES(1,1),(1,3),(2,1),(2,2),(3,4),(3,5),(4,2),(4,3),(5,2),(5,4),(5,5);
INSERT Job VALUES(1,N'Senior Full Stack Developer c#',N'Lập trình C#',1,1,7000),(2,N'Chuyên viên lập trình web',N'Lập trình web',5,2,7000);
