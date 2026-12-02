namespace Lab3.Exercise.Register
{
    internal class DogsContainer
    {
        private Dog[] dogs;
        public int count { get; private set; }
        private int capacity;
        public DogsContainer(int capacity = 16)
        {
            this.capacity = capacity;
            this.dogs = new Dog[capacity];
        }
        private void EnsureCapacity(int MinimumCapacity)
        {
            if (MinimumCapacity > this.capacity)
            {
                Dog[] temp = new Dog[MinimumCapacity];
                for (int i = 0; i < this.count; i++)
                {
                    temp[i] = this.dogs[i];
                }
                this.capacity = MinimumCapacity;
                this.dogs = temp;
            }
        }
        public void Add(Dog dog)
        {
            if (this.count == capacity)
            {
                EnsureCapacity(this.capacity * 2);
            }
            this.dogs[this.count++] = dog;
        }
        public Dog Get(int index)
        {
            return this.dogs[index];
        }
        public void put(int index, Dog dog)
        {
            this.dogs[index] = dog;
        }
        public void Insert(int index, Dog dog)
        {
            if (this.count == capacity)
            {
                EnsureCapacity(this.capacity * 2);
            }
            for (int i = this.count; i > index; i--)
            {
                this.dogs[i] = this.dogs[i - 1];
            }
            this.dogs[index] = dog;
            count++;
        }
        public void RemoweAt(int index)
        {
            for (int i = index; i < this.count - 1; i++)
            {
                this.dogs[i] = this.dogs[i + 1];
            }
            this.count--;
            dogs[count] = null;
        }
        public void Remowe(Dog dog)
        {
            for (int i = 0; i < this.count; i++)
            {
                if (this.dogs[i].ID == dog.ID)
                {
                    RemoweAt(i);
                    return;
                }
            }
        }
        public bool contains(Dog dog)
        {
            for (int i = 0; i < this.count; i++)
            {
                if (this.dogs[i].Equals(dog))
                {
                    return true;
                }
            }
            return false;
        }
        public void sort()
        {
            bool flag = true;
            while (flag)
            {
                flag = false;
                for (int i = 0; i < this.count - 1; i++)
                {
                    Dog a = this.dogs[i];
                    Dog b = this.dogs[i + 1];
                    if (a.CompareTo(b) > 0)
                    {
                        this.dogs[i] = b;
                        this.dogs[i + 1] = a;
                        flag = true;
                    }
                }
            }
        }
        public DogsContainer(DogsContainer container) : this()
        {
            for (int i = 0; i < container.count; i++)
            {
                Dog dog = container.Get(i);
                Dog copy = new Dog(dog.ID, dog.name, dog.breed, dog.BirthDate, dog.Gender, dog.LastVaccinationDate);
                this.Add(copy);
            }
        }
        public DogsContainer Intersect(DogsContainer other)
        {
            DogsContainer result = new DogsContainer();
            for (int i = 0; i < this.count; i++)
            {
                Dog current = this.dogs[i];
                if (other.contains(current))
                {
                    result.Add(current);
                }
            }
            return result;
        }
    }
}
