namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // a) What happens when a DeliveryAddress variable is
            // copied into another variable and the copy is modified?

            /*
             ( struct is a value type )
             we put a copy of the values (City & Street) in the other variable ,
             changing the variable in the copy doesn't affect the values of the original .
             they are not related to each others .
             */

                      // ===================================
            // b)  What happens when a Customer variable is copied into another variable
            // and one variable modifies the object

            /*
             * ( Class is a Reference type )
             we put the reference of the original object into the copy , 
             so if we changed the copy we are changing the original ,
             they are related to each others .
             */

            #endregion
        }
    }
}
