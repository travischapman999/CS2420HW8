
using System;
using System.Collections.Generic;

// =============================================
// PART A: TRACE BY HAND
// =============================================

// A1. Start with an empty max heap. Insert these values one at a time:
// 15, 40, 25, 50, 10, 45
// Write the array after each insert. For each insert, say how many swaps happened while the new item moved up.
//
// Insert 15:
// Array: [15]
// Swaps: 0
//
// Insert 40:
// Array: [40, 15]
// Swaps: 1
//
// Insert 25:
// Array: [40, 15, 25]
// Swaps: 0
//
// Insert 50:
// Array: [50, 40, 25, 15]
// Swaps: 2
//
// Insert 10:
// Array: [50, 40, 25, 15, 10]
// Swaps: 0
//
// Insert 45:
// Array: [50, 40, 45, 15, 10, 25]
// Swaps: 1


// A2. Use your final heap from A1. Call RemoveMax() two times. For each call, write the value that is returned and the array after the call.
//
// Starting heap: [50, 40, 45, 15, 10, 25]
//
// First RemoveMax():
// Returned: 50
// Array: [45, 40, 25, 15, 10]
//
// Second RemoveMax():
// Returned: 45
// Array: [40, 10, 25, 15]


// A3. Run BuildMaxHeap on this array:
// [5, 12, 3, 20, 8, 15, 1]
// Write the index where the first Heapify call starts and why. Then write the array after each Heapify call.
//
// First Heapify starts at index 2.
//
// The last non-leaf node is calculated using:
// (n / 2) - 1
// (7 / 2) - 1 = 2
//
// Heapify at index 2:
// [5, 12, 15, 20, 8, 3, 1]
//
// Heapify at index 1:
// [5, 20, 15, 12, 8, 3, 1]
//
// Heapify at index 0:
// [20, 12, 15, 5, 8, 3, 1]
//
// Final max heap:
// [20, 12, 15, 5, 8, 3, 1]


// A4. Use your final array from A3. Do the first two rounds of heap sort (swap the top with the last heap item, then Heapify the top with the smaller heap size). Write the array after each round, and mark which part is already sorted.
//
// Starting max heap:
// [20, 12, 15, 5, 8, 3, 1]
//
// Round 1:
// Swap the top and last item:
// [1, 12, 15, 5, 8, 3, 20]
//
// Heapify with size 6:
// [15, 12, 3, 5, 8, 1, 20]
//
// Sorted portion: [20]
//
// Round 2:
// Swap the top and last unsorted item:
// [1, 12, 3, 5, 8, 15, 20]
//
// Heapify with size 5:
// [12, 8, 3, 5, 1, 15, 20]
//
// Sorted portion: [15, 20]


// A5. Start with an empty min heap. Insert the same values as A1:
// 15, 40, 25, 50, 10, 45.
// Write the final array.
//
// Final min heap:
// [10, 15, 25, 50, 40, 45]


// A6. Fill in this table with the Big O of each operation, then explain in 2 or 3 sentences why a binary heap is the usual choice for a priority queue.
//
// Way to build it       Insert       Peek       RemoveMax
// Unsorted list         O(1)         O(n)       O(n)
// Sorted list           O(n)         O(1)       O(1)
// Binary heap           O(log n)     O(1)       O(log n)
//
// A binary heap is usually the best choice for a priority queue because it provides O(log n) insertion and removal while keeping the highest-priority item accessible in O(1). It provides a good balance between inserting, viewing, and removing items.
//
//
// A7. Give two real-life examples where a priority queue is a good fit. For each one, say what the items are and what the priority is.
//
// 1. Hospital emergency room:
// Items: Patients waiting for treatment.
// Priority: Severity of their medical emergency.
//
// 2. Printer queue:
// Items: Documents waiting to print.
// Priority: Importance or priority assigned to each job.


// =============================================
// PART B: CODE
// =============================================





class Program
{
	static void Main()
	{


		MinPriorityQueue queue = new MinPriorityQueue();

		queue.Insert(15);
		queue.Insert(40);
		queue.Insert(25);
		queue.Insert(50);
		queue.Insert(10);
		queue.Insert(45);


		Console.Write("RemoveMin results: ");

		while (!queue.IsEmpty)
		{
			Console.Write(queue.RemoveMin());

			if (!queue.IsEmpty)
			{
				Console.Write(", ");
			}
		}

		Console.WriteLine();



		try
		{
			queue.RemoveMin();
		}
		catch (InvalidOperationException ex)
		{
			Console.WriteLine("Exception: " + ex.Message);
		}


		// B2. Write static bool IsMaxHeap(int[] arr).


		int[] heap1 = { 90, 70, 80, 30, 60, 50 };
		int[] heap2 = { 50, 40, 30, 45, 10 };
		int[] heap3 = { 10, 20, 30 };
		int[] heap4 = { 7 };
		int[] heap5 = { };

		Console.WriteLine(IsMaxHeap(heap1));
		Console.WriteLine(IsMaxHeap(heap2));
		Console.WriteLine(IsMaxHeap(heap3));
		Console.WriteLine(IsMaxHeap(heap4));
		Console.WriteLine(IsMaxHeap(heap5));
		Console.WriteLine();


		// B3. Write static void HeapSort(int[] arr) that sorts from small to large.


		int[] numbers = { 5, 12, 3, 20, 8, 15, 1 };

		HeapSort(numbers);

		Console.WriteLine("Sorted array:");
		PrintArray(numbers);

		BuildMaxHeap(numbers);
		Console.Write("Is Max Heap:");
		Console.WriteLine(IsMaxHeap(numbers));


		// B4. Write static int[] TopK(int[] scores, int k) that returns the k biggest scores, biggest first.

		Console.WriteLine();

		int[] scores = { 42, 17, 99, 63, 8, 75, 31 };

		int[] topScores = TopK(scores, 3);

		Console.Write("Top 3 scores:");
		PrintArray(topScores);
	}


	// B2. Check if every parent in the array is bigger than or equal to its children.

	static bool IsMaxHeap(int[] arr)
	{
		for (int i = 0; i < arr.Length; i++)
		{
			int left = 2 * i + 1;
			int right = 2 * i + 2;

			if (left < arr.Length && arr[i] < arr[left])
			{
				return false;
			}

			if (right < arr.Length && arr[i] < arr[right])
			{
				return false;
			}
		}

		return true;
	}


	// B3. Heapify: make the subtree rooted at index i satisfy the max heap property.

	static void Heapify(int[] arr, int size, int i)
	{
		int largest = i;

		int left = 2 * i + 1;
		int right = 2 * i + 2;

		if (left < size && arr[left] > arr[largest])
		{
			largest = left;
		}

		if (right < size && arr[right] > arr[largest])
		{
			largest = right;
		}

		if (largest != i)
		{
			int temp = arr[i];
			arr[i] = arr[largest];
			arr[largest] = temp;

			Heapify(arr, size, largest);
		}
	}


	// B3. BuildMaxHeap: turn the array into a max heap.

	static void BuildMaxHeap(int[] arr)
	{
		int start = arr.Length / 2 - 1;

		for (int i = start; i >= 0; i--)
		{
			Heapify(arr, arr.Length, i);
		}
	}


	// B3. HeapSort: sort the array from smallest to largest using a max heap.

	static void HeapSort(int[] arr)
	{
		BuildMaxHeap(arr);

		for (int i = arr.Length - 1; i > 0; i--)
		{
			int temp = arr[0];
			arr[0] = arr[i];
			arr[i] = temp;

			Heapify(arr, i, 0);
		}
	}


	// B4. TopK: return the k biggest scores, biggest first. Keep a min priority queue containing at most k items.

	static int[] TopK(int[] scores, int k)
	{
		if (k <= 0)
		{
			return new int[0];
		}

		PriorityQueue<int, int> pq = new PriorityQueue<int, int>();

		foreach (int score in scores)
		{
			pq.Enqueue(score, score);

			if (pq.Count > k)
			{
				pq.Dequeue();
			}
		}

		int[] result = new int[pq.Count];

		for (int i = result.Length - 1; i >= 0; i--)
		{
			result[i] = pq.Dequeue();
		}

		return result;
	}


	// B5. What is the Big O of your TopK method? Why is it better than sorting the whole array when k is small?
	//
	// The time complexity is O(n log k), where n is the number of scores and k is the number of biggest scores we want. This is better than sorting the entire array, which takes O(n log n), when k is small because we only maintain a priority queue containing at most k items.



	static void PrintArray(int[] arr)
	{
		Console.WriteLine("[" + string.Join(", ", arr) + "]");
	}
}

// B1. MinPriorityQueue class.
class MinPriorityQueue
{
	private List<int> minHeap = new List<int>();

	public int Count
	{
		get { return minHeap.Count; }
	}

	public bool IsEmpty
	{
		get { return minHeap.Count == 0; }
	}

	public void Insert(int priority)
	{
		minHeap.Add(priority);

		int index = minHeap.Count - 1;

		while (index > 0)
		{
			int parent = (index - 1) / 2;

			if (minHeap[index] < minHeap[parent])
			{
				int temp = minHeap[index];
				minHeap[index] = minHeap[parent];
				minHeap[parent] = temp;

				index = parent;
			}
			else
			{
				break;
			}
		}
	}

	public int Peek()
	{
		if (IsEmpty)
		{
			throw new InvalidOperationException("Priority queue is empty.");
		}

		return minHeap[0];
	}

	public int RemoveMin()
	{
		if (IsEmpty)
		{
			throw new InvalidOperationException("Priority queue is empty.");
		}

		int min = minHeap[0];

		minHeap[0] = minHeap[minHeap.Count - 1];
		minHeap.RemoveAt(minHeap.Count - 1);

		int index = 0;

		while (true)
		{
			int left = 2 * index + 1;
			int right = 2 * index + 2;

			int smallest = index;

			if (left < minHeap.Count && minHeap[left] < minHeap[smallest])
			{
				smallest = left;
			}

			if (right < minHeap.Count && minHeap[right] < minHeap[smallest])
			{
				smallest = right;
			}

			if (smallest == index)
			{
				break;
			}

			int temp = minHeap[index];
			minHeap[index] = minHeap[smallest];
			minHeap[smallest] = temp;

			index = smallest;
		}

		return min;
	}
}