// Last updated: 11/30/2026, 10:40:39 PM
1public class Cashier {
2
3    private readonly int everyNthCustomer;
4    private readonly int discountPercent;
5    private readonly int[] priceById;
6
7    private int customerCount;
8
9    public Cashier(int n, int discount, int[] products, int[] prices) {
10        
11        everyNthCustomer = n;
12        discountPercent = discount;
13        customerCount = 0;
14
15        priceById = new int[201];
16
17        for (int i = 0; i < products.Length; i++)
18        {
19            priceById[products[i]] = prices[i];
20        }
21
22    }
23    
24    public double GetBill(int[] product, int[] amount) {
25        
26        customerCount++;
27
28        double bill = 0;
29
30        for (int i = 0; i < product.Length; i++)
31        {
32            int productId = product[i];
33            int quantity = amount[i];
34
35            bill += priceById[productId] * quantity;
36        }
37
38        if (customerCount % everyNthCustomer == 0)
39        {
40            bill *= (100 - discountPercent) / 100.0;
41        }
42
43        return bill;
44        
45    }
46}
47
48/**
49 * Your Cashier object will be instantiated and called as such:
50 * Cashier obj = new Cashier(n, discount, products, prices);
51 * double param_1 = obj.GetBill(product,amount);
52 */