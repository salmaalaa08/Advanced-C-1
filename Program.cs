namespace AdvancedC1
{
    class Program
    {
        static void Main()
        {
            #region Q1
            // Generics: uses type parameters that are replaced with actual types when you create an instance. The type parameter T acts as a placeholder.
            // Why use generics: compile-time type checking, no boxing/unboxing for value types, one implementation for all types, and better IDE support and discovery
            #endregion
            #region Q2
            // class Container<T>
            // {
            //     private T[] items = new T[100];
            //     private int count = 0;

            //     public void Add(T item)
            //     {
            //         items[count++] = item;
            //     }

            //     public T Get(int index)
            //     {
            //         if (index < 0 || index >= count)
            //             throw new IndexOutOfRangeException("Invalid index.");
            //         return items[index];
            //     }
            // }
            #endregion
            #region Q3
            // Generic classes can have multiple type parameters. Common examples: Dictionary<TKey, TValue>, Tuple<T1, T2>.
            // class Pair<TKey, TValue>
            // {
            //     public TKey Key { get; set; }
            //     public TValue Value { get; set; }
            // }
            #endregion
            #region Q4
            // A generic method declares its own type parameter(s). It can exist in both generic and non-generic classes. The compiler often infers the type argument.
            // static void Swap<T>(ref T a, ref T b)
            // {
            //     T temp = a;
            //     a = b;
            //     b = temp;
            // }
            #endregion
            #region Q5
            // static T FindMax<T>(T a, T b) where T : IComparable<T>
            // {
            //     return a.CompareTo(b) > 0 ? a : b;
            // }
            #endregion
            #region Q6
            // define contracts with type parameters. Classes implementing them specify the actual types.
            // public interface IRepository<T> where T : class
            // {
            //     T? GetById(int id);
            //     IEnumerable<T> GetAll();
            //     void Add(T entity);
            //     void Update(T entity);
            //     void Delete(int id);
            // }
            #endregion
            #region Q7
            // estricts T to value types only. Useful when you need value semantics (copy, no null).
            // public struct Nullable<T> where T : struct
            // {
            //     private readonly bool _hasValue;
            //     private readonly T _value;

            //     public bool HasValue => _hasValue;
            //     public T Value => _hasValue ? _value 
            //         : throw new InvalidOperationException();

            //     public Nullable(T value)
            //     {
            //         _hasValue = true;
            //         _value = value;
            //     }
            // }
            #endregion
            #region Q8
            // restricts T to reference types only. This allows T to be null and enables reference comparison.
            // public class Cache<T> where T : class
            // {
            //     private T? _cachedItem;

            //     public T? Get() => _cachedItem;

            //     public void Set(T item)
            //     {
            //         _cachedItem = item;
            //     }

            //     public void Clear()
            //     {
            //         _cachedItem = null; // ✅ Allowed because T is class
            //     }

            //     public bool IsSame(T other)
            //     {
            //         return ReferenceEquals(_cachedItem, other);
            //     }
            // }
            #endregion
            #region Q9
            // requires T to have a public parameterless constructor. This allows you to create instances of T inside the generic code.
            // public class Factory<T> where T : new()
            // {
            //     public T Create()
            //     {
            //         return new T(); // ✅ Allowed because of new() constraint
            //     }

            //     public List<T> CreateMany(int count)
            //     {
            //         var list = new List<T>();
            //         for (int i = 0; i < count; i++)
            //         {
            //             list.Add(new T());
            //         }
            //         return list;
            //     }
            // }
            #endregion
            #region Q10
            // equires T to implement a specific interface. This enables calling interface methods on type parameter.
            // public class Sorter<T> where T : IComparable<T>
            // {
            //     public void BubbleSort(T[] array)
            //     {
            //         for (int i = 0; i < array.Length - 1; i++)
            //         {
            //             for (int j = 0; j < array.Length - i - 1; j++)
            //             {
            //                 // ✅ CompareTo available because of constraint
            //                 if (array[j].CompareTo(array[j + 1]) > 0)
            //                 {
            //                     (array[j], array[j + 1]) = (array[j + 1], array[j]);
            //                 }
            //             }
            //         }
            //     }
            //     public T FindMax(T[] array)
            //     {
            //         T max = array[0];
            //         foreach (var item in array)
            //         {
            //             if (item.CompareTo(max) > 0) max = item;
            //         }
            //         return max;
            //     }
            // }
            #endregion
            #region Q11
            // Restricts T to a specific base class or any class that inherits from it.
            // class Shape
            // {
            //     public virtual double Area() => 0;
            // }
            // class Circle : Shape
            // {
            //     public double Radius { get; set; }
            //     public Circle(double r) { Radius = r; }
            //     public override double Area() => Math.PI * Radius * Radius;
            // }
            // class ShapeProcessor<T> where T : Shape
            // {
            //     public void PrintArea(T shape)
            //     {
            //         Console.WriteLine($"Area: {shape.Area():F2}");  // Area() available because T : Shape
            //     }
            // }
            #endregion
            #region Q12
            // You can combine multiple constraints for a single type parameter, and have different constraints for different type parameters.
            // public class EntityManager<T> where T : class, IEntity, new()
            // {
            //     public T CreateAndSave()
            //     {
            //         var entity = new T();
            //         entity.Id = Guid.NewGuid();
            //         return entity;
            //     }
            // }
            #endregion
            #region Q13
            // returns the default value for type T: null for reference types, 0/false for value types.
            #endregion
            #region Q14
            // class SafeList<T>
            // {
            //     private T[] items = new T[10];

            //     public T this[int index]
            //     {
            //         get
            //         {
            //             if (index >= 0 && index < items.Length)
            //                 return items[index];
            //             return default;
            //         }
            //         set
            //         {
            //             if (index >= 0 && index < items.Length)
            //                 items[index] = value;
            //         }
            //     }
            // }
            #endregion
            #region Q15
            // allows you to use a more derived type than originally specified. Marked with out keyword. T can only appear in output positions.
            #endregion
            #region Q16
            // allows you to use a less derived type than originally specified. Marked with in keyword. T can only appear in input positions.
            #endregion
            #region Q17
            // Covariance (out): Derived → Base, Output only (return).
            // Contravariance (in): Base → Derived, Input only (parameter).
            #endregion
            #region Q18
            // Each closed generic type has its own copy of static fields. List<int> and List<string> have separate static data.
            #endregion
            #region Q19
            // Generic classes can inherit from other generic or non-generic classes. 
            // Several patterns are possible: Inherit and Pass Type Parameter, Inherit with Concrete Type and Add New Type Parameter
            #endregion
            #region Q20
            // class Cache<TKey, TValue>
            // {
            //     private Dictionary<TKey, (TValue value, DateTime expiry)> data
            //         = new Dictionary<TKey, (TValue, DateTime)>();
            //     public void Add(TKey key, TValue value, int seconds)
            //     {
            //         data[key] = (value, DateTime.Now.AddSeconds(seconds));
            //     }
            //     public TValue Get(TKey key)
            //     {
            //         if (data.ContainsKey(key))
            //         {
            //             var item = data[key];
            //             if (DateTime.Now < item.expiry)
            //                 return item.value;
            //         }
            //         return default;
            //     }
            //     public bool Contains(TKey key)
            //     {
            //         return data.ContainsKey(key);
            //     }
            //     public void Remove(TKey key)
            //     {
            //         if (data.ContainsKey(key))
            //             data.Remove(key);
            //     }
            // }
            #endregion
        }
    }
}