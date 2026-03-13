namespace ADV01
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
        // Q1: 
        // A generic class is a class that can work with different data types using a type parameter.
        // Generics are used to improve code reusability, type safety, and performance.


        // Q2: 
        class Container<T>
        {
            private T item;

            public void Add(T value)
            {
                item = value;
            }

            public T Get()
            {
                return item;
            }
        }


        // Q3: 
        // Multiple type parameters allow a generic class to use more than one data type.

        class Pair<TKey, TValue>
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }

            public Pair(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }
        }


        // Q4: 
        // A generic method is a method that can work with different data types.

        class GenericMethods
        {
            public static void Swap<T>(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }
        }


        // Q5: 

        class MaxFinder
        {
            public static T FindMax<T>(T a, T b) where T : IComparable<T>
            {
                if (a.CompareTo(b) > 0)
                    return a;

                return b;
            }
        }


        // Q6: 
        // A generic interface defines methods that can work with different data types.

        interface IRepository<T>
        {
            void Add(T item);
            void Remove(T item);
            T GetById(int id);
        }


        // Q7:
        // The struct constraint restricts the generic type to value types.

        class StructExample<T> where T : struct
        {
            public T Value;
        }


        // Q8:
        // The class constraint restricts the generic type to reference types.

        class ClassExample<T> where T : class
        {
            public T Data;
        }


        // Q9:
        // The new() constraint requires the type to have a parameterless constructor.

        class Factory<T> where T : new()
        {
            public T Create()
            {
                return new T();
            }
        }


        // Q10:
        // This constraint requires the generic type to implement a specific interface.

        class ComparableExample<T> where T : IComparable<T>
        {
            public T Max(T a, T b)
            {
                return a.CompareTo(b) > 0 ? a : b;
            }
        }


        // Q11: 
        // The base class constraint requires the generic type to inherit from a specific base class.

        class Animal
        {
            public void Speak()
            {

            }
        }

        class AnimalContainer<T> where T : Animal
        {
            public void MakeSound(T animal)
            {
                animal.Speak();
            }
        }


        // Q12:
        // Multiple constraints allow combining several restrictions on a generic type.

        class MultiConstraint<T> where T : class, IComparable<T>, new()
        {
            public T Create()
            {
                return new T();
            }
        }


        // Q13: 
        // The default keyword returns the default value of a type.
        // For example: 0 for int, false for bool, and null for reference types.


        // Q14:

        class SafeList<T>
        {
            private List<T> items = new List<T>();

            public void Add(T item)
            {
                items.Add(item);
            }

            public T Get(int index)
            {
                if (index >= 0 && index < items.Count)
                    return items[index];

                return default(T);
            }
        }


        // Q15:
        // Covariance allows using a more derived type than originally specified.
        // The 'out' keyword is used for return types in generic interfaces or delegates.

        interface IProducer<out T>
        {
            T Produce();
        }


        // Q16:
        // Contravariance allows using a less derived type than originally specified.
        // The 'in' keyword is used for input parameters in generic interfaces or delegates.

        interface IConsumer<in T>
        {
            void Consume(T item);
        }


        // Q17: 
        // Covariance (out) is used for return types.
        // Contravariance (in) is used for method parameters.


        // Q18:
        // Static members are maintained separately for each closed generic type.

        class Counter<T>
        {
            public static int Count;
        }


        // Q19:

        class BaseClass<T>
        {
            public T Data;
        }

        class DerivedClass<T> : BaseClass<T>
        {

        }


        // Q20: 

        class CacheItem<TValue>
        {
            public TValue Value { get; set; }
            public DateTime Expiration { get; set; }
        }

        class Cache<TKey, TValue>
        {
            private Dictionary<TKey, CacheItem<TValue>> cache =
                new Dictionary<TKey, CacheItem<TValue>>();

            public void Add(TKey key, TValue value, int seconds)
            {
                cache[key] = new CacheItem<TValue>
                {
                    Value = value,
                    Expiration = DateTime.Now.AddSeconds(seconds)
                };
            }

            public TValue Get(TKey key)
            {
                if (cache.ContainsKey(key))
                {
                    var item = cache[key];

                    if (DateTime.Now < item.Expiration)
                        return item.Value;
                    else
                        cache.Remove(key);
                }

                return default(TValue);
            }

            public bool Contains(TKey key)
            {
                return cache.ContainsKey(key);
            }

            public void Remove(TKey key)
            {
                cache.Remove(key);
            }
        }
    }
}


