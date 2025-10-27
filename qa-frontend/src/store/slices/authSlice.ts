import { createSlice, PayloadAction } from '@reduxjs/toolkit'
import { UserDTO } from '../../types'
import { act } from 'react'

interface AuthState {
  user: UserDTO | null
  token: string | null
  role:string|null
  isAuthenticated: boolean
  loading : boolean
}

const initialState: AuthState = {
  user: null,
  token: localStorage.getItem('token'),
  role: localStorage.getItem('userRole'),
  isAuthenticated: !!localStorage.getItem('token'),
  loading : false,
}

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setCredentials: (state, action: PayloadAction<{ user: UserDTO; token: string }>) => {
      state.user = action.payload.user
      state.token = action.payload.token
      state.isAuthenticated = true
      state.loading = false
      localStorage.setItem('token', action.payload.token)
    },

    setToken: (state, action: PayloadAction<{ token: string; role: string }>) => { 
      state.token = action.payload.token
      state.role=action.payload.role
      state.isAuthenticated = true
      state.loading = false
      localStorage.setItem('token', action.payload.token);
      localStorage.setItem('userRole', action.payload.role);
    },

    logout: (state) => {
      state.user = null;
      state.token = null;
      state.isAuthenticated = false;
      localStorage.removeItem('token');
      localStorage.removeItem('userRole');
    },
  },
})

export const { setCredentials, setToken, logout } = authSlice.actions
export default authSlice.reducer;