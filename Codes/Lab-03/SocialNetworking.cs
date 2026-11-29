using System;
using System.Collections.Generic;

namespace Lab03
{
    public class SocialNetworking
    {
        public class User
        {
            public string Name;
            public HashSet<string> Friends;
            public HashSet<string> Interests;
        }

        public static void Run()
        {
            Dictionary<string, User> users = new Dictionary<string, User>();

            while (true)
            {
                Console.WriteLine("Social Networking Application");
                Console.WriteLine();
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. Add Friend");
                Console.WriteLine("3. Add Interest");
                Console.WriteLine("4. Find Mutual Friends");
                Console.WriteLine("5. Suggest Friends by Interest");
                Console.WriteLine("6. Remove Duplicate Tags");
                Console.WriteLine("7. Back to Main Menu");
                Console.WriteLine();
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddUser(users);
                        break;
                    case 2:
                        AddFriend(users);
                        break;
                    case 3:
                        AddInterest(users);
                        break;
                    case 4:
                        FindMutualFriends(users);
                        break;
                    case 5:
                        SuggestFriendsByInterest(users);
                        break;
                    case 6:
                        RemoveDuplicateTags(users);
                        break;
                    case 7:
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

        public static void AddUser(Dictionary<string, User> users)
        {
            Console.WriteLine("Add User");
            Console.WriteLine();

            Console.Write("Enter User Name: ");
            string name = Console.ReadLine();

            User user = new User
            {
                Name = name,
                Friends = new HashSet<string>(),
                Interests = new HashSet<string>()
            };

            if (users.ContainsKey(name))
            {
                Console.WriteLine("User already exists.");
            }
            else
            {
                users.Add(name, user);
                Console.WriteLine($"User '{name}' added successfully.");
            }
        }

        public static void AddFriend(Dictionary<string, User> users)
        {
            Console.WriteLine("Add Friend");
            Console.WriteLine();

            Console.Write("Enter User Name: ");
            string userName = Console.ReadLine();

            Console.Write("Enter Friend Name: ");
            string friendName = Console.ReadLine();

            if (users.ContainsKey(userName) && users.ContainsKey(friendName))
            {
                users[userName].Friends.Add(friendName);
                users[friendName].Friends.Add(userName);
                Console.WriteLine($"'{friendName}' added as friend of '{userName}'.");
            }
            else
            {
                Console.WriteLine("One or both users not found.");
            }
        }

        public static void AddInterest(Dictionary<string, User> users)
        {
            Console.WriteLine("Add Interest");
            Console.WriteLine();

            Console.Write("Enter User Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Interest: ");
            string interest = Console.ReadLine();

            if (users.ContainsKey(name))
            {
                users[name].Interests.Add(interest);
                Console.WriteLine($"Interest '{interest}' added to '{name}'.");
            }
            else
            {
                Console.WriteLine("User not found.");
            }
        }

        public static void FindMutualFriends(Dictionary<string, User> users)
        {
            Console.WriteLine("Find Mutual Friends");
            Console.WriteLine();

            Console.Write("Enter First User Name: ");
            string user1 = Console.ReadLine();

            Console.Write("Enter Second User Name: ");
            string user2 = Console.ReadLine();

            if (users.ContainsKey(user1) && users.ContainsKey(user2))
            {
                HashSet<string> mutualFriends = new HashSet<string>(users[user1].Friends);
                mutualFriends.IntersectWith(users[user2].Friends);

                Console.WriteLine($"Mutual Friends between '{user1}' and '{user2}':");
                if (mutualFriends.Count == 0)
                {
                    Console.WriteLine("No mutual friends found.");
                }
                else
                {
                    foreach (string friend in mutualFriends)
                    {
                        Console.WriteLine($"- {friend}");
                    }
                }
            }
            else
            {
                Console.WriteLine("One or both users not found.");
            }
        }

        public static void SuggestFriendsByInterest(Dictionary<string, User> users)
        {
            Console.WriteLine("Suggest Friends by Interest");
            Console.WriteLine();

            Console.Write("Enter User Name: ");
            string name = Console.ReadLine();

            if (users.ContainsKey(name))
            {
                User user = users[name];
                Dictionary<string, int> interestMatches = new Dictionary<string, int>();

                foreach (var kvp in users)
                {
                    if (kvp.Key != name)
                    {
                        HashSet<string> commonInterests = new HashSet<string>(user.Interests);
                        commonInterests.IntersectWith(kvp.Value.Interests);
                        interestMatches[kvp.Key] = commonInterests.Count;
                    }
                }

                Console.WriteLine($"Friend Suggestions for '{name}' based on interests:");
                bool found = false;
                foreach (var kvp in interestMatches)
                {
                    if (kvp.Value > 0)
                    {
                        Console.WriteLine($"- {kvp.Key} ({kvp.Value} common interest(s))");
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("No suggestions found.");
                }
            }
            else
            {
                Console.WriteLine("User not found.");
            }
        }

        public static void RemoveDuplicateTags(Dictionary<string, User> users)
        {
            Console.WriteLine("Remove Duplicate Tags");
            Console.WriteLine();

            Console.Write("Enter User Name: ");
            string name = Console.ReadLine();

            if (users.ContainsKey(name))
            {
                HashSet<string> uniqueInterests = new HashSet<string>(users[name].Interests);
                int originalCount = users[name].Interests.Count;
                users[name].Interests = uniqueInterests;
                int duplicateCount = originalCount - uniqueInterests.Count;

                Console.WriteLine($"Removed {duplicateCount} duplicate tag(s).");
                Console.WriteLine($"Unique Interests for '{name}':");
                foreach (string interest in users[name].Interests)
                {
                    Console.WriteLine($"- {interest}");
                }
            }
            else
            {
                Console.WriteLine("User not found.");
            }
        }
    }
}
