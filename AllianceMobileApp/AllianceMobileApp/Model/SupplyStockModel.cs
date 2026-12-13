using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.Model
{
    public class SupplyStockModel
    {
        int item_Id { get; set; }
        int amountToAdd { get; set; }

        public SupplyStockModel( int Item_Id, int AmountToAdd)
        {
            item_Id = Item_Id;
            amountToAdd = AmountToAdd;
        }
    }
}
