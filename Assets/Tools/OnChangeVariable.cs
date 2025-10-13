 public struct OnChangeVariable<T>
 {
     private T _value;
     public T Value
     {
         get => _value;
         set
         {
             if(Value != null && Value.Equals(value))
                 return;

             _value = value;
             OnValueChange?.Invoke(Value);
         }
     }

     public System.Action<T> OnValueChange;

     public static implicit operator T(OnChangeVariable<T> newValue)
     {
         return newValue.Value;
     }
 }