import React from 'react'
import API from '../../../Axios'


function useRegister() {
    const registerUser = async (params) => {
        try {
            const res = await API.post("/register",params)

            return res.data
        }
        catch(err) {
            throw err;
        }
    }

    return {registerUser}
}

export default useRegister
