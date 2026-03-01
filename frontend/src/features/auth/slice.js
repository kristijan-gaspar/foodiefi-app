import {createSlice} from '@reduxjs/toolkit'
import {AUTH_SLICE} from "@utils/slices.js";

const INITIAL_STATE = {
  token: '',
  user: {
    dateOfBirth: undefined,
    email: undefined,
    height: undefined,
    id: undefined,
    name: undefined,
    profilePictureURL: undefined,
    username: undefined,
    weight: undefined,
    following: []
  },
  isLoggedIn: false,
};

export const slice = createSlice({
  name: AUTH_SLICE,
  initialState: INITIAL_STATE,
  reducers: {
    setToken: (state, action) => {
      state.token = action.payload
    },
    setFollowing: (state, action) => {
      state.user.following = action.payload
    },
    setUser: (state, action) => {
      state.user = action.payload;
      state.isLoggedIn = !!action.payload.id
    },
    logout: (state) => {
      state.token = INITIAL_STATE.token;
      state.user = INITIAL_STATE.user
      state.isLoggedIn = INITIAL_STATE.isLoggedIn
    },
  },
})

// Action creators are generated for each case reducer function
export const {
  setFollowing,
  setToken,
  setUser,
  logout
} = slice.actions

export default slice.reducer
