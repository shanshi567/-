using System;
using System.Collections.Generic;
using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public class Inventory
    {
        public Action<ItemInstance, InventoryCell> onItemAdded;
        public Action<ItemInstance, InventoryCell> onItemInserted;
        public Action onItemRemoved;
        public Action onMoneyChanged;

        protected ItemInstance[,] m_grid;
        protected int m_money;

        public static int CellSize = 52;

        public int rows { get; protected set; }

        public int columns { get; protected set; }

        public Dictionary<ItemInstance, InventoryCell> items = new();

        public virtual Vector2 gridSize => new Vector2(columns, rows) * CellSize;

        public int money
        {
            get { return m_money; }

            set
            {
                m_money = Mathf.Max(0, value);
                onMoneyChanged?.Invoke();
            }
        }

        public Inventory(int rows, int columns)
        {
            this.rows = rows;
            this.columns = columns;
            m_grid = new ItemInstance[this.rows, this.columns];
        }

        public virtual bool IsAreaEmpty(int row, int column, int width, int height)
        {
            for (int i = row; i < row + height; i++)
            {
                for (int j = column; j < column + width; j++)
                {
                    if (m_grid[i, j] != null)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public virtual bool IsAreaValid(int row, int column, int width, int height)
        {
            return row >= 0 && column >= 0 && row + height <= rows && column + width <= columns;
        }

        public virtual bool TryAddOrStack(ItemInstance item)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (TryInsertItem(item, i, j))
                    {
                        onItemAdded?.Invoke(item, new(i, j));
                        return true;
                    }
                    else if (TryStackAt(item, i, j))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public virtual bool TryAddItem(ItemInstance item)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (TryInsertItem(item, i, j))
                    {
                        onItemAdded?.Invoke(item, new(i, j));
                        return true;
                    }
                }
            }

            item = null;
            return false;
        }

        public virtual bool TryStackAt(ItemInstance item, int row, int column)
        {
            if (m_grid[row, column] == null) return false;

            return m_grid[row, column].TryStack(item);
        }

        public virtual bool TryInsertItem(ItemInstance item, int row, int column)
        {
            if (!IsAreaValid(row, column, item.data.columns, item.data.rows) ||
                !IsAreaEmpty(row, column, item.data.columns, item.data.rows))
            {
                return false;
            }

            items.Add(item, new(row, column));

            for (int i = row; i < row + item.rows; i++)
            {
                for (int j = column; j < column + item.columns; j++)
                {
                    m_grid[i, j] = item;
                }
            }

            onItemInserted?.Invoke(item, new(row, column));
            return true;
        }

        public virtual bool TryRemoveItem(ItemInstance item)
        {
            if (!items.ContainsKey(item)) return false;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (m_grid[i, j] == item)
                    {
                        m_grid[i, j] = null;
                    }
                }
            }

            items.Remove(item);
            onItemRemoved?.Invoke();
            return true;
        }

        public virtual ItemInstance GetItem(int row, int column) => m_grid[row, column];

        public virtual bool Contains(ItemInstance item) => items.ContainsKey(item);

        public virtual InventoryCell FindPosition(ItemInstance item)
        {
            if (!items.ContainsKey(item))
                return new();

            return items[item];
        }
    }
}
