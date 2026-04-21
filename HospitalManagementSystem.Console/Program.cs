using System.Runtime.CompilerServices;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Models.Enums;
using HospitalManagementSystem.Repository;
using HospitalManagementSystem.Repository.IRepository;
using SharedProject.cs.Models;
using SharedProject.cs.Models.Enums;

IUnitOfWorks _unitOfWorks = new UnitOfWorks();

//Variables
char qua;
int num;

do
{
    Console.WriteLine("Enter 1 To Open Doctor List\nEnter 2 To Open Patient List\nEnter 3 To Open Department List\n" +
                "Enter 4 To Open Treatment List");
    num = Convert.ToInt32(Console.ReadLine());
} while (num != 1 && num != 2 && num != 3 && num != 4);

switch(num)
{
    case 1:
        do
        {
            Console.WriteLine("Enter 1 To Add Doctor\nEnter 2 To Update Doctor\nEnter 3 To Delete Doctor\n" +
                "Enter 4 To GetAll Doctor\nEnter 5 To Installation Trainee Doctor\nEnter 6 To Print Count Certified Doctors");
            num = int.Parse(Console.ReadLine());
        } while (num != 1 && num != 2 && num != 3 && num != 4 && num != 5 && num != 6);

        switch(num)
        {
            case 1:
                do
                {
                    Console.WriteLine("Enter 1 To Add Certified Doctor\nEnter 2 To Add Trainee Doctor\n" +
                            "Enter 3 To Add Contract Doctor");
                    num = int.Parse(Console.ReadLine());
                } while (num != 1 && num != 2 && num != 3);

                switch(num)
                {
                    case 1:
                        CertifiedDoctor doc1 = new CertifiedDoctor();
                        Console.WriteLine("Enter Doctor Name : ");
                        doc1.Name = Console.ReadLine();
                        Console.WriteLine("Enter Doctor Address : ");
                        doc1.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this doctor : ");
                        doc1.DateOfBarth = Convert.ToDateTime(Console.ReadLine());
                        Console.WriteLine("Enter Base Salary for this doctor : ");
                        doc1.BaseSalary = double.Parse(Console.ReadLine());
                        doc1.DateOfEmployment = DateTime.Now;
                        doc1.Type = DoctorType.CertifiedDoctor;

                        _unitOfWorks.Doctors.Add(doc1);
                        break;

                    case 2:
                        TraineeDoctor doc2 = new TraineeDoctor();
                        Console.WriteLine("Enter Doctor Name : ");
                        doc2.Name = Console.ReadLine();
                        Console.WriteLine("Enter Doctor Address : ");
                        doc2.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this doctor : ");
                        doc2.DateOfBarth = Convert.ToDateTime(Console.ReadLine());
                        doc2.StartDate = DateTime.Now;
                        Console.WriteLine("Enter Date of End Trainee : ");
                        doc2.EndDate = Convert.ToDateTime(Console.ReadLine());
                        Console.WriteLine("Enter Base Salary Refrances : ");
                        doc2.BaseSalaryReference = double.Parse(Console.ReadLine());
                        doc2.Type = DoctorType.TraineeDoctor;

                        _unitOfWorks.Doctors.Add(doc2);
                        break;

                    case 3:
                        ContractedDoctor doc3 = new ContractedDoctor();
                        Console.WriteLine("Enter Doctor Name : ");
                        doc3.Name = Console.ReadLine();
                        Console.WriteLine("Enter Doctor Address : ");
                        doc3.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this doctor : ");
                        doc3.DateOfBarth = Convert.ToDateTime(Console.ReadLine());
                        doc3.Type = DoctorType.ContractedDoctor;

                        _unitOfWorks.Doctors.Add(doc3);
                        break;
                }
                break;

            case 2:
                do
                {
                    Console.WriteLine("Enter 1 To Update Certified Doctor\nEnter 2 To Update Trainee Doctor\n" +
                        "Enter 3 To Update Contract Doctor");
                    num = int.Parse(Console.ReadLine());
                } while (num != 1 && num != 2 && num != 3);
                
                switch(num)
                {
                    case 1:
                        Console.WriteLine("Enter The Doctor ID : ");
                        int id1 = int.Parse(Console.ReadLine());
                        CertifiedDoctor doc1 = new CertifiedDoctor();
                        Console.WriteLine("Enter Doctor Name : ");
                        doc1.Name = Console.ReadLine();
                        Console.WriteLine("Enter Doctor Address : ");
                        doc1.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this doctor : ");
                        doc1.DateOfBarth = Convert.ToDateTime(Console.ReadLine());
                        Console.WriteLine("Enter Base Salary for this doctor : ");
                        doc1.BaseSalary = double.Parse(Console.ReadLine());
                        doc1.DateOfEmployment = DateTime.Now;
                        doc1.Type = DoctorType.CertifiedDoctor;
                        doc1.Id = id1;

                        _unitOfWorks.Doctors.Update(doc1);
                        break;

                    case 2:
                        Console.WriteLine("Enter The Doctor ID : ");
                        int id2 = int.Parse(Console.ReadLine());
                        TraineeDoctor doc2 = new TraineeDoctor();
                        Console.WriteLine("Enter Doctor Name : ");
                        doc2.Name = Console.ReadLine();
                        Console.WriteLine("Enter Doctor Address : ");
                        doc2.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this doctor : ");
                        doc2.DateOfBarth = Convert.ToDateTime(Console.ReadLine());
                        doc2.StartDate = DateTime.Now;
                        Console.WriteLine("Enter Date of End Trainee : ");
                        doc2.EndDate = Convert.ToDateTime(Console.ReadLine());
                        Console.WriteLine("Enter Base Salary Refrances : ");
                        doc2.BaseSalaryReference = double.Parse(Console.ReadLine());
                        doc2.Type = DoctorType.TraineeDoctor;
                        doc2.Id = id2;

                        _unitOfWorks.Doctors.Update(doc2);
                        break;

                    case 3:
                        Console.WriteLine("Enter The Doctor ID : ");
                        int id3 = int.Parse(Console.ReadLine());
                        ContractedDoctor doc3 = new ContractedDoctor();
                        Console.WriteLine("Enter Doctor Name : ");
                        doc3.Name = Console.ReadLine();
                        Console.WriteLine("Enter Doctor Address : ");
                        doc3.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this doctor : ");
                        doc3.DateOfBarth = Convert.ToDateTime(Console.ReadLine());
                        doc3.Type = DoctorType.ContractedDoctor;

                        _unitOfWorks.Doctors.Update(doc3);
                        break;
                }
                break;

            case 3:
                Console.WriteLine("Enter The Doctor ID : ");
                int id = int.Parse(Console.ReadLine());

                _unitOfWorks.Doctors.Delete(id);
                break;

            case 4:
                foreach (var doc in _unitOfWorks.Doctors.GetAll())
                    Console.WriteLine($"Name : {doc.Name}, Address : {doc.Address}, DateOfBarth : {doc.DateOfBarth.ToShortDateString()}, " +
                        $"Type : {doc.Type.ToString()}");
                break;

            case 5:
                Console.WriteLine("Enter The Doctor ID : ");
                int docId = int.Parse(Console.ReadLine());

                _unitOfWorks.Doctors.InstallationTraineeDoctor(docId);
                break;

            case 6:
                Console.WriteLine(_unitOfWorks.Doctors.CountOfCertifiedDoctors());
                break;

        }
        break;

    case 2:
        do
        {
            Console.WriteLine("Enter 1 To Add Patient\nEnter 2 To Update Patient\nEnter 3 To Delete Patient\n" +
                "Enter 4 To GetAll Patients\nEnter 5 To Discharge Patient\n" +
                "Enter 6 To Admission Patient\nEnter 7 To Display Patients with date\n" +
                "Enter 8 To Print count Patients in department and date\nEnter 9 To print all Tratments for patient");
            num = int.Parse(Console.ReadLine());
        } while (num != 1 && num != 2 && num != 3 && num != 4 && num != 5 && num != 6 && num != 7 && num != 8 && num != 9);

        switch(num)
        {
            case 1:
                do
                {
                    Console.WriteLine("Enter 1 To Add Internal Patient\nEnter 2 To Add External Patient");
                    num = int.Parse(Console.ReadLine());
                } while (num != 1 && num != 2);

                switch(num)
                {
                    case 1:
                        InternalPatient patient1 = new InternalPatient();
                        Console.WriteLine("Enter Patient Name : ");
                        patient1.Name = Console.ReadLine();
                        Console.WriteLine("Enter Patient Address : ");
                        patient1.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this patient : ");
                        patient1.DateOfBirth = Convert.ToDateTime(Console.ReadLine());
                        patient1.Type = PatientType.InternalPatient;

                        _unitOfWorks.Patients.Add(patient1);
                        break;

                    case 2:
                        ExternalPatient patient2 = new ExternalPatient();
                        Console.WriteLine("Enter Patient Name : ");
                        patient2.Name = Console.ReadLine();
                        Console.WriteLine("Enter Patient Address : ");
                        patient2.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this patient : ");
                        patient2.DateOfBirth = DateTime.Parse(Console.ReadLine());
                        patient2.Type = PatientType.ExternalPatient;

                        _unitOfWorks.Patients.Add(patient2);
                        break;
                }
                break;

            case 2:
                do
                {
                    Console.WriteLine("Enter 1 To Update Internal Patient\nEnter 2 To Update External Patient");
                    num = int.Parse(Console.ReadLine());
                } while (num != 1 && num != 2);

                switch(num)
                {
                    case 1:
                        Console.WriteLine("Enter The Patient ID : ");
                        int id1 = int.Parse(Console.ReadLine());
                        InternalPatient patient1 = new InternalPatient();
                        Console.WriteLine("Enter Patient Name : ");
                        patient1.Name = Console.ReadLine();
                        Console.WriteLine("Enter Patient Address : ");
                        patient1.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this patient : ");
                        patient1.DateOfBirth = Convert.ToDateTime(Console.ReadLine());
                        patient1.Type = PatientType.InternalPatient;

                        _unitOfWorks.Patients.Update(patient1);
                        break;

                    case 2:
                        Console.WriteLine("Enter The Patient ID : ");
                        int id2 = int.Parse(Console.ReadLine());
                        InternalPatient patient2 = new InternalPatient();
                        Console.WriteLine("Enter Patient Name : ");
                        patient2.Name = Console.ReadLine();
                        Console.WriteLine("Enter Patient Address : ");
                        patient2.Address = Console.ReadLine();
                        Console.WriteLine("Enter DateOfBirth for this patient : ");
                        patient2.DateOfBirth = Convert.ToDateTime(Console.ReadLine());
                        patient2.Type = PatientType.InternalPatient;

                        _unitOfWorks.Patients.Update(patient2);
                        break;
                }
                break;

            case 3:
                Console.WriteLine("Enter The Patient ID : ");
                int id = int.Parse(Console.ReadLine());

                _unitOfWorks.Patients.Delete(id);
                break;

            case 4:
                foreach (var patient in _unitOfWorks.Patients.GetAll())
                    Console.WriteLine($"Name : {patient.Name}\tAddress : {patient.Address}\t" +
                        $"DateOfBirth : {patient.DateOfBirth.ToShortDateString()}\tType : {patient.Type}");

                break;

            case 5:
                Console.WriteLine("Enter the patient Id : ");
                int id3 = int.Parse(Console.ReadLine());

                _unitOfWorks.Patients.PatientDischarge(id3);
                break;

            case 6:
                Console.WriteLine("Enter the patient Id : ");
                int id4 = int.Parse(Console.ReadLine());

                _unitOfWorks.Patients.PatientAdmission(id4);
                break;

            case 7:
                Console.WriteLine("Enter Date from : ");
                DateTime dfrom = Convert.ToDateTime(Console.ReadLine());
                Console.WriteLine("Enter Date to : ");
                DateTime dto = Convert.ToDateTime(Console.ReadLine());

                _unitOfWorks.Patients.DisplayPatientsWithDate(dfrom, dto);
                break;

            case 8:
                Console.WriteLine("Enter Date from : ");
                DateTime dfrom1 = Convert.ToDateTime(Console.ReadLine());
                Console.WriteLine("Enter Date to : ");
                DateTime dto1 = Convert.ToDateTime(Console.ReadLine());
                Console.WriteLine("Enter number of department : ");
                int dep = int.Parse(Console.ReadLine());

                _unitOfWorks.Patients.CountPatientsInDepartmentAndDate(dep, dfrom1, dto1);
                break;

            case 9:
                Console.WriteLine("Enter The patient Id : ");
                int id5 = int.Parse(Console.ReadLine());

                _unitOfWorks.Patients.DisplayAllTreatmentsForPatient(id5);
                break;
        }
        break;

    case 3:
        do
        {
            Console.WriteLine("Enter 1 To Add Department\nEnter 2 To Delete Department\nEnter 3 To GetAll Departments");
            num = int.Parse(Console.ReadLine());
        } while (num != 1 && num != 2 && num != 3);

        switch(num)
        {
            case 1:
                Department department = new Department();
                department.Name = Console.ReadLine();

                _unitOfWorks.Departments.Add(department);
                break;

            case 2:
                Console.WriteLine("Enter The department Id : ");
                int id = int.Parse(Console.ReadLine());

                _unitOfWorks.Departments.Delete(id);
                break;

            case 3:
                foreach (var dep in _unitOfWorks.Departments.GetAll())
                    Console.WriteLine($"Name : {dep.Name}");

                break;
        }
        break;

    case 4:
        do
        {
            Console.WriteLine("Enter 1 To Add Treatment\nEnter 2 To Get All Treatment");
            num = int.Parse(Console.ReadLine());
        } while (num != 1 && num != 2);

        switch(num)
        {
            case 1:
                do
                {
                    Console.WriteLine("Enter 1 To Add Internal Treatment\nEnter 2 To Add External Treatment");
                    num = int.Parse(Console.ReadLine());
                } while (num != 1 && num != 2);

                switch(num)
                {
                    case 1:
                        InternalTreatment treatment1 = new InternalTreatment();

                }
        }
}