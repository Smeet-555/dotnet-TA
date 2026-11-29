using System;
using System.Collections.Generic;

namespace Lab03
{
    public class RolePermissionSystem
    {
        public static void Run()
        {
            Dictionary<string, HashSet<string>> rolePermissions = new Dictionary<string, HashSet<string>>();

            while (true)
            {
                Console.WriteLine("Role-Based Permission System");
                Console.WriteLine();
                Console.WriteLine("1. Assign Role");
                Console.WriteLine("2. Add Permission to Role");
                Console.WriteLine("3. Check Permission");
                Console.WriteLine("4. Merge Permissions");
                Console.WriteLine("5. Display All Roles");
                Console.WriteLine("6. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AssignRole(rolePermissions);
                        break;
                    case 2:
                        AddPermission(rolePermissions);
                        break;
                    case 3:
                        CheckPermission(rolePermissions);
                        break;
                    case 4:
                        MergePermissions(rolePermissions);
                        break;
                    case 5:
                        DisplayAllRoles(rolePermissions);
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        public static void AssignRole(Dictionary<string, HashSet<string>> rolePermissions)
        {
            Console.WriteLine("Assign Role");
            Console.WriteLine();

            Console.Write("Enter Role Name: ");
            string role = Console.ReadLine();

            if (!rolePermissions.ContainsKey(role))
            {
                rolePermissions[role] = new HashSet<string>();
                Console.WriteLine($"Role '{role}' created successfully.");
            }
            else
            {
                Console.WriteLine($"Role '{role}' already exists.");
            }
        }

        public static void AddPermission(Dictionary<string, HashSet<string>> rolePermissions)
        {
            Console.WriteLine("Add Permission to Role");
            Console.WriteLine();

            Console.Write("Enter Role Name: ");
            string role = Console.ReadLine();

            if (rolePermissions.ContainsKey(role))
            {
                Console.Write("Enter Permission: ");
                string permission = Console.ReadLine();

                rolePermissions[role].Add(permission);
                Console.WriteLine($"Permission '{permission}' added to role '{role}'.");
            }
            else
            {
                Console.WriteLine($"Role '{role}' not found.");
            }
        }

        public static void CheckPermission(Dictionary<string, HashSet<string>> rolePermissions)
        {
            Console.WriteLine("Check Permission");
            Console.WriteLine();

            Console.Write("Enter Role Name: ");
            string role = Console.ReadLine();

            Console.Write("Enter Permission to check: ");
            string permission = Console.ReadLine();

            if (rolePermissions.ContainsKey(role))
            {
                if (rolePermissions[role].Contains(permission))
                {
                    Console.WriteLine($"Role '{role}' has permission '{permission}'.");
                }
                else
                {
                    Console.WriteLine($"Role '{role}' does NOT have permission '{permission}'.");
                }
            }
            else
            {
                Console.WriteLine($"Role '{role}' not found.");
            }
        }

        public static void MergePermissions(Dictionary<string, HashSet<string>> rolePermissions)
        {
            Console.WriteLine("Merge Permissions");
            Console.WriteLine();

            Console.Write("Enter First Role Name: ");
            string role1 = Console.ReadLine();

            Console.Write("Enter Second Role Name: ");
            string role2 = Console.ReadLine();

            if (rolePermissions.ContainsKey(role1) && rolePermissions.ContainsKey(role2))
            {
                HashSet<string> mergedPermissions = new HashSet<string>(rolePermissions[role1]);
                mergedPermissions.UnionWith(rolePermissions[role2]);

                Console.WriteLine($"Merged Permissions for '{role1}' and '{role2}':");
                foreach (string permission in mergedPermissions)
                {
                    Console.WriteLine($"- {permission}");
                }
            }
            else
            {
                Console.WriteLine("One or both roles not found.");
            }
        }

        public static void DisplayAllRoles(Dictionary<string, HashSet<string>> rolePermissions)
        {
            Console.WriteLine("Display All Roles");
            Console.WriteLine();

            if (rolePermissions.Count == 0)
            {
                Console.WriteLine("No roles found.");
                return;
            }

            foreach (var kvp in rolePermissions)
            {
                Console.WriteLine($"Role: {kvp.Key}");
                Console.WriteLine("Permissions:");
                foreach (string permission in kvp.Value)
                {
                    Console.WriteLine($"  - {permission}");
                }
                Console.WriteLine();
            }
        }
    }
}
