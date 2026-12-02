#nullable disable
using HospitalSystem.src;
using System;

namespace HospitalSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            MyMap<string, string> patientRecords = new MyMap<string, string>();
            MySet<string> erContagions = new MySet<string>();
            MySet<string> icuContagions = new MySet<string>();
            MyPriorityQueue<string> triageQueue = new MyPriorityQueue<string>();
            MyStack<string> doctorActionLog = new MyStack<string>();
            MyQueue<string> pharmacyQueue = new MyQueue<string>();


            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("==========================================================");
                Console.WriteLine("     HOSPITAL EMERGENCY ROOM & PATIENT MANAGEMENT SYSTEM  ");
                Console.WriteLine("==========================================================");
                Console.WriteLine($" [Status] Records: {patientRecords.Count} | Triage: {triageQueue.Count} | Actions: {doctorActionLog.Count} | Pharmacy: {pharmacyQueue.Count}");
                Console.WriteLine("----------------------------------------------------------");
                Console.WriteLine(" 1. [Map]            Register / Lookup Patient Medical Record");
                Console.WriteLine(" 2. [Priority Queue] Admit Patient to ER Triage");
                Console.WriteLine(" 3. [Priority Queue] Treat Next Highest-Urgency Patient");
                Console.WriteLine(" 4. [Stack]          Log Doctor Procedure / Undo Last Action");
                Console.WriteLine(" 5. [Queue]          Process Outpatient Pharmacy Pickup Line");
                Console.WriteLine(" 6. [Set]            Manage & Compare Ward Contagions");
                Console.WriteLine(" 0. Exit System");
                Console.WriteLine("==========================================================");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            HandlePatientRecords(patientRecords);
                            break;
                        case "2":
                            AdmitToTriage(patientRecords, triageQueue);
                            break;
                        case "3":
                            TreatNextPatient(triageQueue, doctorActionLog, pharmacyQueue);
                            break;
                        case "4":
                            ManageDoctorActions(doctorActionLog);
                            break;
                        case "5":
                            ProcessPharmacyLine(pharmacyQueue);
                            break;
                        case "6":
                            ManageContagions(erContagions, icuContagions);
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine("Shutting down Hospital System...");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please select 0-6.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    
                    Console.WriteLine($"[SYSTEM ALERT]: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to return to the main menu...");
                    Console.ReadKey();
                }
            }
        }

        
        static void HandlePatientRecords(MyMap<string, string> records)
        {
            Console.WriteLine("--- PATIENT MEDICAL RECORDS (CUSTOM MAP) ---");
            Console.Write("1. Add/Update Record  |  2. Lookup by Patient ID: ");
            string sub = Console.ReadLine();

            if (sub == "1")
            {
                Console.Write("Enter Patient ID (e.g., P-103): ");
                string id = Console.ReadLine();
                Console.Write("Enter Details (Name | Age | Allergies): ");
                string info = Console.ReadLine();
                records.Put(id, info);
                Console.WriteLine($"Saved record for {id}.");
            }
            else if (sub == "2")
            {
                Console.Write("Enter Patient ID to search: ");
                string id = Console.ReadLine();
                string result = records.Get(id);
                Console.WriteLine($"-> Record Found: {result}");
            }
        }

        
        static void AdmitToTriage(MyMap<string, string> records, MyPriorityQueue<string> triage)
        {
            Console.WriteLine("--- ADMIT PATIENT TO ER TRIAGE (PRIORITY QUEUE) ---");
            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine();

            string summary = records.ContainsKey(id) ? records.Get(id).Split('|')[0].Trim() : "Walk-in Patient";

            Console.Write("Enter Chief Complaint / Condition: ");
            string condition = Console.ReadLine();

            Console.Write("Assign Priority (1 = Critical, 2 = Urgent, 3 = Non-Urgent): ");
            if (!int.TryParse(Console.ReadLine(), out int priority) || priority < 1 || priority > 3)
            {
                Console.WriteLine("Invalid priority. Defaulting to 3 (Non-Urgent).");
                priority = 3;
            }

            string entry = $"{id} ({summary}) - {condition} [Priority {priority}]";
            triage.Enqueue(entry, priority);
            Console.WriteLine($"Admitted to Triage: {entry}");
        }

        
        static void TreatNextPatient(MyPriorityQueue<string> triage, MyStack<string> actions, MyQueue<string> pharmacy)
        {
            Console.WriteLine("--- DISPATCHING HIGHEST-URGENCY PATIENT ---");
            string patient = triage.Dequeue();
            Console.WriteLine($"Now Treating: {patient}");

            string logEntry = $"Treated {patient} at {DateTime.Now:HH:mm:ss}";
            actions.Push(logEntry);
            Console.WriteLine($"[Stack] Logged procedure: '{logEntry}'");

            pharmacy.Enqueue(patient);
            Console.WriteLine($"[Queue] Forwarded patient to Pharmacy Pickup Line.");
        }

       
        static void ManageDoctorActions(MyStack<string> actions)
        {
            Console.WriteLine("--- DOCTOR PROCEDURE LOG (CUSTOM STACK - LIFO) ---");
            Console.Write("1. Log New Action  |  2. View Last Action (Peek)  |  3. Undo Last Action (Pop): ");
            string sub = Console.ReadLine();

            if (sub == "1")
            {
                Console.Write("Enter medical action performed: ");
                string act = Console.ReadLine();
                actions.Push(act);
                Console.WriteLine("Action pushed onto stack.");
            }
            else if (sub == "2")
            {
                Console.WriteLine($"-> Most Recent Action: {actions.Peek()}");
            }
            else if (sub == "3")
            {
                string undone = actions.Pop();
                Console.WriteLine($"-> UNDONE (Popped): {undone}");
            }
        }

       
        static void ProcessPharmacyLine(MyQueue<string> pharmacy)
        {
            Console.WriteLine("--- OUTPATIENT PHARMACY PICKUP LINE (CUSTOM QUEUE - FIFO) ---");
            if (pharmacy.IsEmpty())
            {
                Console.WriteLine("Pharmacy line is currently empty.");
                return;
            }

            Console.WriteLine($"Next in line (Peek): {pharmacy.Peek()}");
            Console.Write("Serve this patient now? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                string served = pharmacy.Dequeue();
                Console.WriteLine($"-> Dispensed medication and discharged: {served}");
            }
        }

        
        static void ManageContagions(MySet<string> erSet, MySet<string> icuSet)
        {
            Console.WriteLine("--- ACTIVE CONTAGION REGISTRY (CUSTOM SET) ---");
            Console.WriteLine("1. Add Contagion to ER Ward");
            Console.WriteLine("2. Compare ER & ICU Contagions (Union, Intersection, Difference)");
            Console.Write("Select: ");
            string sub = Console.ReadLine();

            if (sub == "1")
            {
                Console.Write("Enter Contagion Name: ");
                string name = Console.ReadLine();
                bool added = erSet.Add(name);
                Console.WriteLine(added
                    ? $"Registered '{name}' in ER Ward."
                    : $"Duplicate rejected: '{name}' is already registered.");
            }
            else if (sub == "2")
            {
                Console.WriteLine("\nER Ward Contagions:  " + string.Join(", ", erSet.ToArray()));
                Console.WriteLine("ICU Ward Contagions: " + string.Join(", ", icuSet.ToArray()));

                MySet<string> union = erSet.Union(icuSet);
                MySet<string> intersection = erSet.Intersection(icuSet);
                MySet<string> difference = erSet.Difference(icuSet);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("Union (All Active):        " + string.Join(", ", union.ToArray()));
                Console.WriteLine("Intersection (Both Wards): " + string.Join(", ", intersection.ToArray()));
                Console.WriteLine("Difference (ER Only):      " + string.Join(", ", difference.ToArray()));
            }
        }
    }
}
